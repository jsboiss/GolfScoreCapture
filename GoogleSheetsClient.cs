using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace GolfTracker;

internal static class GoogleSheetsClient
{
    private static readonly HttpClient Http = new();

    public static async Task PostScores(string webhookUrl, IEnumerable<ScoreEntry> scores)
    {
        var payload = new
        {
            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            scores = scores.Select(s => new { name = s.Name, score = s.Score })
        };

        var json = JsonSerializer.Serialize(payload);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await Http.PostAsync(webhookUrl, content);
        response.EnsureSuccessStatusCode();
    }
}
