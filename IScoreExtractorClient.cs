namespace GolfTracker;

public interface IScoreExtractorClient
{
    Task<List<ScoreEntry>> ExtractScores(string base64Image);
}
