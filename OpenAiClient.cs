using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace GolfTracker;

public class OpenAiClient(string apiKey) : IScoreExtractorClient
{
    private const string ApiUrl = "https://api.openai.com/v1/chat/completions";
    private const string Model = "gpt-4o";

    private HttpClient HttpClient { get; } = CreateHttpClient(apiKey);

    private static HttpClient CreateHttpClient(string apiKey)
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return client;
    }

    public async Task<List<ScoreEntry>> ExtractScores(string base64Image)
    {
        var requestBody = new
        {
            model = Model,
            max_tokens = 1024,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new
                        {
                            type = "image_url",
                            image_url = new { url = $"data:image/png;base64,{base64Image}" }
                        },
                        new
                        {
                            type = "text",
                            text = """
                                This is a Golf With Friends end-of-round leaderboard.
                                Extract every player's name and their total stroke count.
                                Return ONLY a JSON array with no extra text, like:
                                [{"name":"Player1","score":24},{"name":"Player2","score":31}]
                                If no leaderboard is visible, return an empty array: []
                                """
                        }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(requestBody);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await HttpClient.PostAsync(ApiUrl, content);

        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseJson);

        var text = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "[]";

        return ParseScores(text);
    }

    private static List<ScoreEntry> ParseScores(string text)
    {
        var jsonText = Regex.Match(text, @"\[.*\]", RegexOptions.Singleline).Value;
        if (string.IsNullOrWhiteSpace(jsonText))
        {
            return [];
        }

        using var doc = JsonDocument.Parse(jsonText);
        var entries = new List<ScoreEntry>();

        foreach (var element in doc.RootElement.EnumerateArray())
        {
            var name = element.GetProperty("name").GetString() ?? "";
            var score = element.GetProperty("score").GetInt32();
            if (!string.IsNullOrWhiteSpace(name))
            {
                entries.Add(new ScoreEntry(name, score));
            }
        }

        return entries;
    }
}
