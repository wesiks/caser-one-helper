using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace CaserOneHelper;

internal sealed class WebViewFeed : IDisposable
{
    private const string DefaultUserAgent =
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36";

    private readonly Action<DropItem> _onDrop;
    private readonly Action<string> _onStatus;
    private readonly Action<string> _onLog;

    private AppConfig _config;
    private Control? _host;
    private WebView2? _webView;
    private Panel? _overlayPanel;
    private Label? _overlayLabel;

    private bool _attached;
    private bool _disposed;
    private bool _showingChallenge;
    private bool _wsOpen;
    private int _retryCount;
    private string _activeWsUrl = "";
    private string _lastLoggedRedirect = "";
    private DateTime _lastInjectUtc = DateTime.MinValue;
    private DateTime _lastErrorLogUtc = DateTime.MinValue;

    private System.Windows.Forms.Timer? _watchdogTimer;
    private System.Windows.Forms.Timer? _titleTimer;

    public WebViewFeed(AppConfig config, Action<DropItem> onDrop, Action<string> onStatus, Action<string> onLog)
    {
        _config = config;
        _onDrop = onDrop;
        _onStatus = onStatus;
        _onLog = onLog;
    }

    public void Attach(Control host)
    {
        if (_attached)
            return;

        _attached = true;
        _host = host;

        if (host.IsHandleCreated)
            host.BeginInvoke(InitializeAsync);
        else
            host.HandleCreated += (_, _) => host.BeginInvoke(InitializeAsync);
    }

    public void ApplyConfig(AppConfig newConfig)
    {
        _config = newConfig;
        _retryCount = 0;
        _wsOpen = false;
        _activeWsUrl = "";
        _lastLoggedRedirect = "";
        _lastInjectUtc = DateTime.MinValue;

        if (_disposed || _webView?.CoreWebView2 == null)
            return;

        _onLog($"Смена домена → {_config.NormalizedDomain} ({_config.PageUrl})");
        _onStatus($"Переключение: {_config.NormalizedDomain}…");

        try
        {
            _webView.CoreWebView2.ExecuteScriptAsync(
                "try{window.__cohStopping=true;if(window.__cohPing){clearInterval(window.__cohPing);window.__cohPing=null;}if(window.__cohTimer){clearTimeout(window.__cohTimer);window.__cohTimer=null;}if(window.__cohWs){window.__cohWs.close();window.__cohWs=null;}}catch(e){}");
        }
        catch
        {
        }

        Navigate(silent: true);
    }

    public void Dispose()
    {
        _disposed = true;
        try { _watchdogTimer?.Stop(); } catch { }
        try { _titleTimer?.Stop(); } catch { }

        try
        {
            if (_host != null && _host.IsHandleCreated && !_host.IsDisposed)
                _host.BeginInvoke(Cleanup);
            else
                Cleanup();
        }
        catch
        {
            Cleanup();
        }
    }

    private async void InitializeAsync()
    {
        if (_disposed || _host == null || _host.IsDisposed)
            return;

        try
        {
            _onStatus("Chromium boot…");
            EnsureOverlay();

            _webView = new WebView2
            {
                Visible = false,
                Width = 2,
                Height = 2,
                Left = -4000,
                Top = -4000,
                TabStop = true
            };
            _host.Controls.Add(_webView);

            var profileDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CaserOneHelper",
                "wv2-profile");
            Directory.CreateDirectory(profileDir);

            var options = new CoreWebView2EnvironmentOptions("--lang=ru-RU,ru,en-US,en");
            var env = await CoreWebView2Environment.CreateAsync(null, profileDir, options);
            await _webView.EnsureCoreWebView2Async(env);

            var core = _webView.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = true;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = false;
            core.Settings.UserAgent = DefaultUserAgent;
            core.Settings.IsWebMessageEnabled = true;

            core.AddWebResourceRequestedFilter("*://*/*", CoreWebView2WebResourceContext.All);
            core.WebResourceRequested += OnWebResourceRequested;
            core.WebMessageReceived += OnWebMessageReceived;
            core.NavigationCompleted += OnNavigationCompleted;
            core.DocumentTitleChanged += (_, _) => _ = CheckPageStateAsync();
            core.ProcessFailed += (_, args) =>
            {
                _onLog($"Chromium process: {args.ProcessFailedKind}");
                _onStatus("Chromium crash — restart…");
                if (!_showingChallenge)
                    ScheduleNavigate(2500);
            };

            _titleTimer = new System.Windows.Forms.Timer { Interval = 2000 };
            _titleTimer.Tick += (_, _) =>
            {
                if (!_disposed)
                    _ = CheckPageStateAsync();
            };
            _titleTimer.Start();

            HideChallenge();
            _onStatus("WS boot…");
            Navigate(silent: true);

            _watchdogTimer = new System.Windows.Forms.Timer { Interval = 2000 };
            _watchdogTimer.Tick += (_, _) =>
            {
                if (!_disposed && !_showingChallenge)
                    _ = WatchdogTickAsync();
            };
            _watchdogTimer.Start();
        }
        catch (Exception ex)
        {
            _onStatus("Нет WebView2 Runtime");
            _onLog($"Chromium init fail: {ex.Message}");
            _onLog("Поставь Evergreen WebView2 Runtime (Edge).");
        }
    }

    private void OnWebResourceRequested(object? sender, CoreWebView2WebResourceRequestedEventArgs e)
    {
        try
        {
            if (!Uri.TryCreate(e.Request.Uri, UriKind.Absolute, out var uri))
                return;

            var host = uri.Host.ToLowerInvariant();
            var cfgHost = _config.NormalizedDomain.Split(':')[0];
            var currentHost = "";
            if (_webView?.CoreWebView2 != null && Uri.TryCreate(_webView.CoreWebView2.Source, UriKind.Absolute, out var srcUri))
                currentHost = srcUri.Host.ToLowerInvariant();

            bool shouldAttach =
                host == cfgHost ||
                host.EndsWith("." + cfgHost, StringComparison.Ordinal) ||
                (!string.IsNullOrEmpty(currentHost) && (host == currentHost || host.EndsWith("." + currentHost, StringComparison.Ordinal))) ||
                host.EndsWith(".ddos-guard.net", StringComparison.Ordinal) ||
                host == "ddos-guard.net";

            if (!shouldAttach)
                return;

            e.Request.Headers.SetHeader("Accept-Language", "ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7");
            e.Request.Headers.SetHeader("sec-ch-ua", "\"Google Chrome\";v=\"131\", \"Chromium\";v=\"131\", \"Not_A Brand\";v=\"24\"");
            e.Request.Headers.SetHeader("sec-ch-ua-mobile", "?0");
            e.Request.Headers.SetHeader("sec-ch-ua-platform", "\"Windows\"");
        }
        catch
        {
        }
    }

    private void EnsureOverlay()
    {
        if (_host == null || _overlayPanel != null)
            return;

        _overlayPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 44,
            BackColor = Color.FromArgb(26, 20, 40),
            Visible = false
        };
        _overlayLabel = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(255, 232, 208),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 14, 0),
            Text = "DDoS-Guard: пройди проверку / капчу в окне ниже. После этого лента подключится сама."
        };
        var hint = new Label
        {
            Dock = DockStyle.Right,
            AutoSize = false,
            Width = 220,
            ForeColor = Color.FromArgb(160, 144, 176),
            Font = new Font("Segoe UI", 8.5f),
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(8, 0, 14, 0),
            Text = "после капчи окно свернётся"
        };
        _overlayPanel.Controls.Add(_overlayLabel);
        _overlayPanel.Controls.Add(hint);
        _host.Controls.Add(_overlayPanel);
    }

    private void ShowChallenge(string message)
    {
        if (_host == null || _webView == null)
            return;

        if (_overlayLabel != null)
            _overlayLabel.Text = message;

        if (!_showingChallenge)
        {
            _showingChallenge = true;
            _onLog("Капча/защита: WebView на весь экран — пройди проверку.");
        }

        _onStatus("Капча — пройди проверку в окне");
        if (_overlayPanel != null)
        {
            _overlayPanel.Visible = true;
            _overlayPanel.BringToFront();
        }
        _webView.Dock = DockStyle.Fill;
        _webView.Visible = true;
        _webView.BringToFront();
        _overlayPanel?.BringToFront();
    }

    private void HideChallenge()
    {
        if (_webView == null)
            return;

        if (_showingChallenge)
        {
            _showingChallenge = false;
            _onLog("Защита пройдена — WebView свёрнут, слушаем ленту.");
        }

        if (_overlayPanel != null)
            _overlayPanel.Visible = false;

        _webView.Dock = DockStyle.None;
        _webView.Visible = false;
        _webView.Width = 2;
        _webView.Height = 2;
        _webView.Left = -4000;
        _webView.Top = -4000;
        _webView.SendToBack();
    }

    private void Navigate(bool silent = false)
    {
        if (_webView?.CoreWebView2 == null || _disposed)
            return;

        _retryCount++;
        _wsOpen = false;
        if (!silent && !_showingChallenge)
            ShowChallenge($"Загрузка {_config.NormalizedDomain}…");

        _onStatus(_retryCount > 1 ? $"Отпечаток: retry #{_retryCount}…" : $"Отпечаток: {_config.NormalizedDomain}…");
        try
        {
            _webView.CoreWebView2.Navigate(_config.PageUrl);
        }
        catch (Exception ex)
        {
            _onLog($"Navigate: {ex.Message}");
            ScheduleNavigate(3000);
        }
    }

    private async void OnNavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        if (_disposed || _webView?.CoreWebView2 == null)
            return;

        if (!e.IsSuccess)
        {
            _onLog($"Nav fail status={e.HttpStatusCode} ({e.WebErrorStatus}) — {_config.PageUrl}");
            ShowChallenge($"Ошибка загрузки ({e.HttpStatusCode}). Проверь домен или нажми «Домен» вверху.");
            ScheduleNavigate(5000);
            return;
        }

        LogIfRedirected();

        await Task.Delay(200);
        if (_disposed || _webView?.CoreWebView2 == null)
            return;

        if (await IsChallengePageAsync())
        {
            ShowChallenge("DDoS-Guard / капча — пройди проверку в этом окне. Лента подключится сама.");
            return;
        }

        await InjectScriptAsync();
    }

    private void LogIfRedirected()
    {
        if (_webView?.CoreWebView2 == null)
            return;

        if (!Uri.TryCreate(_webView.CoreWebView2.Source, UriKind.Absolute, out var srcUri))
            return;

        var srcHost = srcUri.Host.ToLowerInvariant();
        var cfgHost = _config.NormalizedDomain.Split(':')[0];
        if (!string.IsNullOrEmpty(srcHost) && srcHost != cfgHost && _lastLoggedRedirect != srcHost)
        {
            _lastLoggedRedirect = srcHost;
            _onLog($"Редирект: {cfgHost} → {srcHost} (WS подключится к {srcHost})");
        }
    }

    private async Task InjectScriptAsync()
    {
        if (_disposed || _webView?.CoreWebView2 == null)
            return;

        try
        {
            _lastInjectUtc = DateTime.UtcNow;
            await _webView.CoreWebView2.ExecuteScriptAsync(BuildInjectScript());
            _onStatus("Chromium WS…");
        }
        catch (Exception ex)
        {
            _onLog($"Inject: {ex.Message}");
            ScheduleNavigate(4000);
        }
    }

    private async Task CheckPageStateAsync()
    {
        if (_disposed || _webView?.CoreWebView2 == null)
            return;

        try
        {
            if (await IsChallengePageAsync())
            {
                ShowChallenge("DDoS-Guard / капча — пройди проверку в этом окне. Лента подключится сама.");
            }
            else if (!_wsOpen)
            {
                var state = await GetJsStateAsync();
                if (state != "open" && state != "connecting" && CanReinject())
                    await InjectScriptAsync();
            }
            else if (_showingChallenge)
            {
                HideChallenge();
            }
        }
        catch
        {
        }
    }

    private async Task WatchdogTickAsync()
    {
        if (_disposed || _showingChallenge || _webView?.CoreWebView2 == null)
            return;

        try
        {
            if (await IsChallengePageAsync())
            {
                ShowChallenge("Снова капча — пройди проверку в окне.");
                return;
            }

            var state = await GetJsStateAsync();
            if (state != "open" && state != "connecting" && CanReinject())
            {
                _onLog("WS watchdog: reconnect");
                await InjectScriptAsync();
            }
        }
        catch
        {
            ScheduleNavigate(3000);
        }
    }

    private bool CanReinject() => (DateTime.UtcNow - _lastInjectUtc) >= TimeSpan.FromSeconds(6);

    private async Task<bool> IsChallengePageAsync()
    {
        if (_webView?.CoreWebView2 == null)
            return false;

        var res = await _webView.CoreWebView2.ExecuteScriptAsync(@"(function(){
  const t = (document.title||'').toLowerCase();
  const b = (document.body && (document.body.innerText||'')) || '';
  const low = b.toLowerCase();
  if (t.includes('ddos') || t.includes('guard')) return true;
  if (low.includes('checking your browser')) return true;
  if (low.includes('ddos-guard')) return true;
  if (low.includes('could not verify')) return true;
  if (low.includes('manual check')) return true;
  if (low.includes('looks too much like a bot')) return true;
  if (low.includes('complete the manual')) return true;
  if (document.querySelector('#ddg-iframe, iframe[src*=""ddos""], .ddos-guard, .cf-challenge, #challenge-form')) return true;
  return false;
})()");
        return res.Trim() == "true";
    }

    private async Task<string> GetJsStateAsync()
    {
        if (_webView?.CoreWebView2 == null)
            return "dead";

        var raw = await _webView.CoreWebView2.ExecuteScriptAsync(
            "(function(){try{return window.__cohState||'dead';}catch(e){return 'dead';}})()");
        return JsonSerializer.Deserialize<string>(raw) ?? "dead";
    }

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        string text;
        try
        {
            text = e.TryGetWebMessageAsString();
        }
        catch
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(text))
            return;

        try
        {
            using var doc = JsonDocument.Parse(text);
            var root = doc.RootElement;
            var type = root.TryGetProperty("t", out var tProp) ? tProp.GetString() : null;

            switch (type)
            {
                case "open":
                    _wsOpen = true;
                    _retryCount = 0;
                    _activeWsUrl = root.TryGetProperty("url", out var urlProp) ? (urlProp.GetString() ?? "") : _config.DefaultWebSocketUrl;
                    HideChallenge();
                    _onStatus("WS live (Chromium)");
                    _onLog($"Подключено к {_activeWsUrl} [Chromium]");
                    break;

                case "close":
                    _wsOpen = false;
                    _onStatus("WS closed — reconnect…");
                    if (root.TryGetProperty("code", out var codeProp) && (DateTime.UtcNow - _lastErrorLogUtc).TotalSeconds >= 5)
                    {
                        var code = codeProp.GetInt32();
                        var reason = root.TryGetProperty("reason", out var reasonProp) ? (reasonProp.GetString() ?? "") : "";
                        var wsUrl = root.TryGetProperty("url", out var cuProp) ? (cuProp.GetString() ?? "") : "";
                        if (code != 1000 && code != 1005)
                        {
                            _lastErrorLogUtc = DateTime.UtcNow;
                            _onLog($"WS close code={code}{(string.IsNullOrEmpty(reason) ? "" : " reason=" + reason)} ({wsUrl})");
                        }
                    }
                    break;

                case "error":
                    _onStatus("WS error — wait…");
                    if ((DateTime.UtcNow - _lastErrorLogUtc).TotalSeconds >= 5)
                    {
                        _lastErrorLogUtc = DateTime.UtcNow;
                        var wsUrl = root.TryGetProperty("url", out var euProp) ? (euProp.GetString() ?? "") : "";
                        _onLog($"WS error ({wsUrl}) — проверь домен или попробуй «Домен» вверху.");
                    }
                    break;

                case "challenge":
                    ShowChallenge("DDoS-Guard / капча — пройди проверку в этом окне.");
                    break;

                case "log":
                    if (root.TryGetProperty("m", out var msgProp))
                    {
                        var msg = msgProp.GetString();
                        if (!string.IsNullOrEmpty(msg))
                            _onLog(msg);
                    }
                    break;

                case "msg":
                    if (root.TryGetProperty("d", out var dataProp))
                        HandleDropMessage(dataProp.GetString() ?? "");
                    break;
            }
        }
        catch
        {
        }
    }

    private void HandleDropMessage(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return;

        raw = raw.Trim();
        while (raw.EndsWith(" /", StringComparison.Ordinal) || (raw.Length > 1 && raw[^1] == '/' && raw[^2] != '/'))
            raw = raw.EndsWith(" /", StringComparison.Ordinal) ? raw[..^2].TrimEnd() : raw[..^1].TrimEnd();

        try
        {
            using var doc = JsonDocument.Parse(raw);
            var drop = DropItem.FromJson(doc.RootElement);
            if (drop != null)
                _onDrop(drop);
        }
        catch
        {
        }
    }

    private void ScheduleNavigate(int delayMs)
    {
        if (_disposed || _host == null || _showingChallenge)
            return;

        var timer = new System.Windows.Forms.Timer { Interval = Math.Max(1000, delayMs) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            timer.Dispose();
            if (!_disposed && !_showingChallenge)
                Navigate(silent: true);
        };
        timer.Start();
    }

    private void Cleanup()
    {
        try { _watchdogTimer?.Dispose(); } catch { }
        try { _titleTimer?.Dispose(); } catch { }
        _watchdogTimer = null;
        _titleTimer = null;

        try
        {
            if (_webView != null)
            {
                try { _webView.CoreWebView2?.Stop(); } catch { }
                _webView.Dispose();
            }
        }
        catch
        {
        }
        _webView = null;

        try { _overlayPanel?.Dispose(); } catch { }
        _overlayPanel = null;
        _overlayLabel = null;
    }

    private string BuildInjectScript()
    {
        var explicitWs = JsonSerializer.Serialize(_config.WsUrl ?? "");
        var wsPath = JsonSerializer.Serialize(_config.NormalizedWsPath);
        return $$"""
(() => {
  const post = (o) => { try { chrome.webview.postMessage(JSON.stringify(o)); } catch (e) {} };
  window.__cohStopping = false;
  if (window.__cohPing) { try { clearInterval(window.__cohPing); } catch (e) {} window.__cohPing = null; }
  if (window.__cohTimer) { try { clearTimeout(window.__cohTimer); } catch (e) {} window.__cohTimer = null; }
  if (window.__cohWs) { try { window.__cohWs.close(); } catch (e) {} window.__cohWs = null; }
  window.__cohState = 'boot';

  const explicitWsUrl = {{explicitWs}};
  const wsPath = {{wsPath}};
  const resolveWsUrl = () => {
    if (explicitWsUrl && explicitWsUrl.length > 0) return explicitWsUrl;
    const proto = location.protocol === 'https:' ? 'wss://' : 'ws://';
    return proto + location.host + wsPath;
  };

  const challengeLike = () => {
    const t = (document.title || '').toLowerCase();
    const b = (document.body && (document.body.innerText || '')) || '';
    const low = b.toLowerCase();
    return t.includes('ddos') || t.includes('guard')
      || low.includes('checking your browser') || low.includes('ddos-guard')
      || low.includes('could not verify') || low.includes('manual check')
      || low.includes('looks too much like a bot') || low.includes('complete the manual')
      || !!document.querySelector('#ddg-iframe, iframe[src*="ddos"], .ddos-guard, .cf-challenge, #challenge-form');
  };

  const send = (ws, event, data) => {
    try {
      if (ws && ws.readyState === 1)
        ws.send(JSON.stringify({ id: String(Date.now()), event: event, data: data }));
    } catch (e) {}
  };

  const bootstrapHttp = () => {
    try {
      fetch('/api/live-drops', { credentials: 'include' })
        .then(r => r.ok ? r.json() : null)
        .then(j => {
          if (!j) return;
          const list = [].concat(j.liveDrops || [], j.hotDrops || []);
          let n = 0;
          for (const d of list) {
            if (!d || n >= 40) break;
            post({ t: 'msg', d: JSON.stringify({ event: 'live_drops.new', data: d }) });
            n++;
          }
          if (n > 0) post({ t: 'log', m: 'HTTP live-drops: ' + n });
        })
        .catch(() => {});
    } catch (e) {}
  };

  const connect = () => {
    if (window.__cohStopping) return;
    if (window.__cohState === 'open' || window.__cohState === 'connecting') return;
    if (challengeLike()) { post({ t: 'challenge' }); window.__cohTimer = setTimeout(arm, 1500); return; }
    window.__cohState = 'connecting';
    const wsUrl = resolveWsUrl();
    try {
      const ws = new WebSocket(wsUrl);
      window.__cohWs = ws;
      ws.onopen = () => {
        window.__cohState = 'open';
        post({ t: 'open', url: wsUrl });
        send(ws, 'subscribe', 'live_drops');
        if (window.__cohPing) clearInterval(window.__cohPing);
        window.__cohPing = setInterval(() => send(ws, 'ping', {}), 30000);
        bootstrapHttp();
      };
      ws.onerror = () => { post({ t: 'error', url: wsUrl }); };
      ws.onclose = (ev) => {
        window.__cohState = 'closed';
        window.__cohWs = null;
        if (window.__cohPing) { clearInterval(window.__cohPing); window.__cohPing = null; }
        post({ t: 'close', url: wsUrl, code: ev ? ev.code : 0, reason: ev ? (ev.reason || '') : '' });
        if (!window.__cohStopping) window.__cohTimer = setTimeout(connect, 2000);
      };
      ws.onmessage = (ev) => {
        try { post({ t: 'msg', d: typeof ev.data === 'string' ? ev.data : '' }); } catch (e) {}
      };
    } catch (e) {
      window.__cohState = 'dead';
      post({ t: 'log', m: 'WS create (' + wsUrl + '): ' + (e && e.message ? e.message : e) });
      if (!window.__cohStopping) window.__cohTimer = setTimeout(connect, 2500);
    }
  };

  const arm = () => {
    if (window.__cohStopping) return;
    if (challengeLike()) {
      post({ t: 'challenge' });
      window.__cohTimer = setTimeout(arm, 1500);
      return;
    }
    connect();
  };

  if (document.readyState === 'complete') window.__cohTimer = setTimeout(arm, 50);
  else window.addEventListener('load', () => { window.__cohTimer = setTimeout(arm, 50); });
  window.__cohTimer = setTimeout(arm, 1000);
})();
""";
    }
}
