namespace BowlingApi.Services;

public interface IScoringService
{
    // Validates one frame's ScoreText (complete frames only). Throws ArgumentException if invalid.
    void ValidateFrame(int frameNumber, string scoreText);

    // Computes the total for a player's ten frames, given each frame's ScoreText in order (F1..F10).
    // Incomplete frames (blank text) contribute nothing.
    int ComputeTotal(IReadOnlyList<string> frameScoreTexts);
}