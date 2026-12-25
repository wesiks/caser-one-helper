namespace CaserOneHelper;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var config = AppConfig.Load();
        var engine = new ScoringEngine();
        var form = new MainForm(engine, config);
        var feed = new WebViewFeed(config, form.EnqueueDrop, form.EnqueueStatus, form.EnqueueLog);

        form.BindFeed(feed);
        form.Shown += (_, _) => feed.Attach(form);

        form.EnqueueLog("Лицензия: Навсегда (Активна)");
        form.EnqueueLog($"Старт. Chromium WS {config.NormalizedDomain} → SCORE.");

        try
        {
            Application.Run(form);
        }
        finally
        {
            feed.Dispose();
        }
    }
}
