namespace GolfTracker;

public static class ScoreWriter
{
    public static void Write(IEnumerable<ScoreEntry> scores)
    {
        var filename = $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv";
        using var writer = new StreamWriter(filename);
        writer.WriteLine("Name,Score");
        foreach (var entry in scores)
            writer.WriteLine($"{EscapeCsv(entry.Name)},{entry.Score}");
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
