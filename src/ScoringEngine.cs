namespace CaserOneHelper;

internal sealed class ScoringEngine
{
    private const int LongWindow = 70;
    private const int ShortWindow = 10;

    private readonly LinkedList<DropItem> _drops = new();
    private readonly Queue<double> _timestamps = new();

    public int DryStreak { get; private set; }
    public int HeatStreak { get; private set; }
    public int LastDryLength { get; private set; }
    public int TotalCount { get; private set; }
    public ScoreResult? LastResult { get; private set; }

    private double _ema = 42.0;

    private static double Median(IReadOnlyList<DropItem> items)
    {
        if (items.Count == 0)
            return 0.0;
        var sorted = items.Select(d => d.Price).OrderBy(p => p).ToList();
        int mid = sorted.Count / 2;
        return sorted.Count % 2 != 0 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2.0;
    }

    private static double Percentile(IReadOnlyList<DropItem> items, double p)
    {
        if (items.Count == 0)
            return 0.0;
        var sorted = items.Select(d => d.Price).OrderBy(x => x).ToList();
        int idx = (int)Math.Clamp(Math.Round((sorted.Count - 1) * p), 0.0, sorted.Count - 1);
        return sorted[idx];
    }

    private static double RelativeMult(DropItem drop, double median) =>
        median > 1.0 ? drop.Price / median : 1.0;

    private static bool IsHot(DropItem drop) =>
        string.Equals(drop.Tag, "HOT", StringComparison.OrdinalIgnoreCase);

    private static bool IsHighMult(DropItem drop, double median) =>
        RelativeMult(drop, median) >= 2.2;

    private static bool IsFat(DropItem drop, double p85, double median) =>
        drop.Price >= p85 || RelativeMult(drop, median) >= 1.75 || (IsHot(drop) && drop.Price >= median);

    private static bool IsGod(DropItem drop, double median) =>
        RelativeMult(drop, median) >= 6.0 || drop.Price >= 18000.0;

    private static bool IsGood(DropItem drop, double p85, double median) =>
        IsFat(drop, p85, median) || IsHighMult(drop, median);

    private static bool IsDry(DropItem drop, double median) =>
        drop.Price < Math.Max(60.0, median * 0.42) && !IsHot(drop);

    private void Push(DropItem drop)
    {
        _drops.AddLast(drop);
        while (_drops.Count > 800)
            _drops.RemoveFirst();

        _timestamps.Enqueue(drop.Timestamp);
        while (_timestamps.Count > LongWindow)
            _timestamps.Dequeue();

        TotalCount++;

        var window = _drops.TakeLast(Math.Min(LongWindow, _drops.Count)).ToList();
        var median = Median(window);
        var p85 = Percentile(window, 0.85);
        var mult = RelativeMult(drop, median);

        if (Math.Abs(drop.Multiplier - mult) > 0.01 || drop.Multiplier < 1.05)
        {
            var updated = drop.WithMultiplier(Math.Round(mult, 2));
            _drops.RemoveLast();
            _drops.AddLast(updated);
            drop = updated;
        }

        if (IsDry(drop, median) && !IsGood(drop, p85, median))
        {
            DryStreak++;
            HeatStreak = 0;
            return;
        }

        if (HeatStreak == 0 && DryStreak > 0)
            LastDryLength = DryStreak;

        HeatStreak = IsGood(drop, p85, median) ? HeatStreak + 1 : 0;
        DryStreak = 0;
    }

    public ScoreResult? AddBatch(IEnumerable<DropItem> batch)
    {
        bool any = false;
        foreach (var drop in batch)
        {
            Push(drop);
            any = true;
        }

        if (!any)
            return LastResult;

        LastResult = Evaluate();
        return LastResult;
    }

    public double DropsPerMinute()
    {
        var list = _timestamps.ToList();
        if (list.Count < 2)
            return 0.0;
        var span = list[^1] - list[0];
        return span > 0.0 ? (list.Count - 1) / span * 60.0 : 0.0;
    }

    public Dictionary<string, double> GetStats()
    {
        var longSlice = _drops.TakeLast(LongWindow).ToList();
        var shortSlice = _drops.TakeLast(ShortWindow).ToList();
        if (longSlice.Count == 0)
        {
            return new Dictionary<string, double>
            {
                ["n"] = 0.0,
                ["avg_price"] = 0.0,
                ["momentum"] = 1.0,
                ["high_mult_share"] = 0.0,
                ["fat_share"] = 0.0,
                ["case_open_rate"] = 0.0,
                ["short_mult"] = 0.0,
                ["short_avg"] = 0.0,
                ["short_fat"] = 0.0,
                ["median"] = 0.0,
                ["p80"] = 0.0,
                ["p85"] = 0.0
            };
        }

        int n = longSlice.Count;
        double avg = longSlice.Average(d => d.Price);
        double shortAvg = shortSlice.Count > 0 ? shortSlice.Average(d => d.Price) : avg;
        double p80 = Percentile(longSlice, 0.8);
        double p85 = Percentile(longSlice, 0.85);
        double med = Median(longSlice);

        return new Dictionary<string, double>
        {
            ["n"] = n,
            ["avg_price"] = avg,
            ["momentum"] = avg > 1.0 ? shortAvg / avg : 1.0,
            ["high_mult_share"] = (double)longSlice.Count(d => IsHighMult(d, med)) / n,
            ["fat_share"] = (double)longSlice.Count(d => IsFat(d, p85, med)) / n,
            ["case_open_rate"] = 0.0,
            ["short_mult"] = shortSlice.Count > 0 ? (double)shortSlice.Count(d => IsHighMult(d, med)) / shortSlice.Count : 0.0,
            ["short_avg"] = shortAvg,
            ["short_fat"] = shortSlice.Count > 0 ? (double)shortSlice.Count(d => IsFat(d, p85, med)) / shortSlice.Count : 0.0,
            ["median"] = med,
            ["p80"] = p80,
            ["p85"] = p85
        };
    }

    public ScoreResult Evaluate()
    {
        var stats = GetStats();
        if (stats["n"] < 12.0 || _drops.Last == null)
            return new ScoreResult("COLD", 32.0, "Ждать", "Мало данных — копим ленту…");

        double score = 38.0;
        var reasons = new List<string>();
        var last = _drops.Last.Value;
        double momentum = stats["momentum"];
        double p85 = stats["p85"];
        double median = stats["median"];
        double lastMult = RelativeMult(last, median);

        if (momentum >= 1.55) { score += 14.0; reasons.Add($"spike ×{momentum:0.00}"); }
        else if (momentum >= 1.25) { score += 9.0; reasons.Add($"рост ×{momentum:0.00}"); }
        else if (momentum >= 1.1) { score += 4.0; }
        else if (momentum <= 0.7) { score -= 12.0; reasons.Add($"просадка ×{momentum:0.00}"); }
        else if (momentum <= 0.9) { score -= 6.0; reasons.Add($"слабее ×{momentum:0.00}"); }

        double highMult = stats["high_mult_share"];
        if (highMult >= 0.16) { score += 11.0; reasons.Add($"×2.2+ {highMult * 100:0}%"); }
        else if (highMult >= 0.09) { score += 7.0; reasons.Add($"×2.2+ {highMult * 100:0}%"); }
        else if (highMult >= 0.05) { score += 3.0; }
        else if (highMult < 0.02) { score -= 5.0; reasons.Add("мало жирных"); }

        double shortMult = stats["short_mult"];
        double shortFat = stats["short_fat"];
        if (shortMult >= 0.35) { score += 14.0; reasons.Add($"сейчас ×2.2+ {shortMult * 100:0}%"); }
        else if (shortMult >= 0.22) { score += 9.0; reasons.Add($"сейчас ×2.2+ {shortMult * 100:0}%"); }
        else if (shortMult >= 0.12) { score += 5.0; }
        else if (shortMult < 0.04) { score -= 4.0; }

        if (shortFat >= 0.4) { score += 12.0; reasons.Add($"сейчас жирные {shortFat * 100:0}%"); }
        else if (shortFat >= 0.25) { score += 8.0; reasons.Add($"сейчас жирные {shortFat * 100:0}%"); }
        else if (shortFat >= 0.15) { score += 4.0; }
        else if (shortFat < 0.08) { score -= 3.0; }

        double fatShare = stats["fat_share"];
        if (fatShare >= 0.22) { score += 6.0; reasons.Add($"жирные {fatShare * 100:0}%"); }
        else if (fatShare >= 0.12) { score += 3.0; }
        else if (fatShare < 0.05) { score -= 3.0; }

        if (LastDryLength >= 8 && HeatStreak >= 2)
        {
            score += Math.Min(12, 5 + LastDryLength / 4);
            reasons.Add($"после суши {LastDryLength}");
        }
        else if (DryStreak >= 10) { score -= 10.0; reasons.Add($"суши ×{DryStreak}"); }
        else if (DryStreak >= 5) { score -= 5.0; reasons.Add($"тише ×{DryStreak}"); }

        if (HeatStreak >= 4) { score += 10.0; reasons.Add($"heat×{HeatStreak}"); }
        else if (HeatStreak >= 3) { score += 6.0; reasons.Add($"heat×{HeatStreak}"); }
        else if (HeatStreak >= 2) { score += 3.0; }

        if (IsGod(last, median)) { score += 14.0; reasons.Add($"{ShortLabel(last)} GOD ×{lastMult:0.0}"); }
        else if (lastMult >= 4.0) { score += 9.0; reasons.Add($"{ShortLabel(last)} ×{lastMult:0.0}"); }
        else if (lastMult >= 2.2) { score += 6.0; reasons.Add($"{ShortLabel(last)} ×{lastMult:0.0}"); }
        else if (IsFat(last, p85, median)) { score += 5.0; reasons.Add($"{ShortLabel(last)} {last.Price:0}₽"); }
        else if (IsDry(last, median)) { score -= 4.0; }
        else if (last.Price < median * 0.85) { score -= 2.0; }

        if (stats["short_avg"] > median * 1.35) { score += 6.0; reasons.Add("короткий avg↑"); }
        else if (stats["short_avg"] < median * 0.7) { score -= 5.0; reasons.Add("короткий avg↓"); }

        if (fatShare >= 0.28 && highMult >= 0.18 && score > 82.0)
            score = 82.0 + (score - 82.0) * 0.4;

        double clamped = Math.Clamp(score, 0.0, 100.0);
        double alpha = clamped >= _ema ? 0.3 : 0.42;
        _ema = (1.0 - alpha) * _ema + alpha * clamped;
        score = Math.Clamp(_ema, 0.0, 100.0);

        var (phase, headline, desc) = score switch
        {
            >= 72.0 => ("FIRE", "Открывать сейчас", "Пик относительно медианы ленты."),
            >= 55.0 => ("HOT", "Можно открывать", "Лента выше фона — хороший момент."),
            >= 38.0 => ("WARM", "Разогрев", "Фон / лёгкий разогрев — можно ждать."),
            _ => ("COLD", "Ждать", "Слабая фаза относительно окна.")
        };

        var reason = reasons.Count > 0 ? $"{desc} · {string.Join("; ", reasons.Take(6))}" : desc;
        return new ScoreResult(phase, score, headline, reason);
    }

    private static string ShortLabel(DropItem drop)
    {
        if (!string.IsNullOrEmpty(drop.Tag))
            return drop.Tag.Length <= 22 ? drop.Tag : drop.Tag[..20] + "…";
        if (!string.IsNullOrEmpty(drop.Name))
            return drop.Name.Length <= 22 ? drop.Name : drop.Name[..20] + "…";
        return "дроп";
    }
}
