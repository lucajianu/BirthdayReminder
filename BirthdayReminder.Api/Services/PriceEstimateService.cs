using System.Text.Json;

namespace BirthdayReminder.Api.Services;

public class PriceEstimateSuggestion
{
    public string Title { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string? Link { get; set; }
}

public class PriceEstimateService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<PriceEstimateService> _logger;

    public PriceEstimateService(HttpClient http, IConfiguration config, ILogger<PriceEstimateService> logger)
    {
        _http = http;
        _config = config;
        _logger = logger;
    }

    public async Task<List<PriceEstimateSuggestion>> SearchPricesAsync(string query)
    {
        var apiKey = _config["SerpApi:ApiKey"];
        if (string.IsNullOrEmpty(apiKey) || apiKey.StartsWith("REPLACE"))
        {
            _logger.LogWarning("SerpAPI key not configured.");
            return new List<PriceEstimateSuggestion>();
        }

        var url = $"https://serpapi.com/search.json?engine=google_shopping&q={Uri.EscapeDataString(query)}&api_key={apiKey}&num=5&gl=us&hl=en";

        try
        {
            var response = await _http.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var results = new List<PriceEstimateSuggestion>();

            if (doc.RootElement.TryGetProperty("shopping_results", out var shoppingResults))
            {
                foreach (var item in shoppingResults.EnumerateArray().Take(5))
                {
                    var title = item.TryGetProperty("title", out var t) ? t.GetString() ?? "" : "";
                    var price = item.TryGetProperty("price", out var p) ? p.GetString() ?? "" : "";
                    var source = item.TryGetProperty("source", out var s) ? s.GetString() ?? "" : "";
                    var link = item.TryGetProperty("link", out var l) ? l.GetString() : null;

                    if (!string.IsNullOrEmpty(price))
                    {
                        results.Add(new PriceEstimateSuggestion
                        {
                            Title = title,
                            Price = price,
                            Source = source,
                            Link = link
                        });
                    }
                }
            }

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SerpAPI request failed for query: {Query}", query);
            return new List<PriceEstimateSuggestion>();
        }
    }
}
