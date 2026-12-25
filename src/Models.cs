using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CaserOneHelper;

internal sealed class DropItem
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public double Price { get; init; }
    public string ImageUrl { get; init; } = "";
    public string Rarity { get; init; } = "";
    public string Tag { get; init; } = "";
    public double CasePrice { get; init; }
    public int Kind { get; init; }
    public string UserName { get; init; } = "";
    public double Multiplier { get; init; }
    public double Timestamp { get; init; }

    public DropItem WithMultiplier(double multiplier) => new()
    {
        Id = Id,
        Name = Name,
        Price = Price,
        ImageUrl = ImageUrl,
        Rarity = Rarity,
        Tag = Tag,
        CasePrice = CasePrice,
        Kind = Kind,
        UserName = UserName,
        Multiplier = multiplier,
        Timestamp = Timestamp
    };

    public static IEnumerable<string> GetImageCandidates(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            yield break;

        yield return url;
        foreach (var size in new[] { "150fx150f", "200fx200f", "96fx96f" })
        {
            var candidate = Regex.Replace(url, @"/\d+fx\d+f/?$", "/" + size, RegexOptions.IgnoreCase);
            if (!string.Equals(candidate, url, StringComparison.OrdinalIgnoreCase))
                yield return candidate;
        }
    }

    public static DropItem? FromJson(JsonElement root)
    {
        try
        {
            var eventName = root.TryGetProperty("event", out var evProp) ? (evProp.GetString() ?? "") : "";
            if (!string.Equals(eventName, "live_drops.new", StringComparison.OrdinalIgnoreCase))
                return null;

            if (!root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object)
                return null;

            var id = data.TryGetProperty("id", out var idProp)
                ? (idProp.ValueKind == JsonValueKind.Number ? idProp.GetRawText() : (idProp.GetString() ?? ""))
                : "";

            var isHot = data.TryGetProperty("hotDrop", out var hotProp) && hotProp.ValueKind == JsonValueKind.True;

            var name = "";
            var image = "";
            var rarity = "";
            var price = 0.0;

            if (data.TryGetProperty("item", out var item) && item.ValueKind == JsonValueKind.Object)
            {
                name = item.TryGetProperty("marketName", out var mn) ? (mn.GetString() ?? "") : "";
                if (string.IsNullOrEmpty(name) && item.TryGetProperty("skin", out var skin))
                    name = skin.GetString() ?? "";

                image = item.TryGetProperty("image", out var imgProp) ? (imgProp.GetString() ?? "") : "";
                rarity = item.TryGetProperty("rarity", out var rarProp)
                    ? (rarProp.ValueKind == JsonValueKind.Number ? rarProp.GetRawText() : (rarProp.GetString() ?? ""))
                    : "";
                price = item.TryGetProperty("price", out var priceProp) ? ParseDouble(priceProp) : 0.0;
            }

            var user = "";
            if (data.TryGetProperty("user", out var userProp) && userProp.ValueKind == JsonValueKind.Object)
                user = userProp.TryGetProperty("nickname", out var nickProp) ? (nickProp.GetString() ?? "") : "";

            return new DropItem
            {
                Id = id,
                Name = name,
                Price = price,
                ImageUrl = image,
                Rarity = rarity,
                Tag = isHot ? "HOT" : "",
                UserName = user,
                Multiplier = isHot ? 1.15 : 1.0,
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0
            };
        }
        catch
        {
            return null;
        }
    }

    private static double ParseDouble(JsonElement el) => el.ValueKind switch
    {
        JsonValueKind.Number => el.TryGetDouble(out var v) ? v : 0.0,
        JsonValueKind.String => double.TryParse(el.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var r) ? r : 0.0,
        _ => 0.0
    };
}

internal sealed record ScoreResult(string Phase, double Score, string Headline, string Reason);
