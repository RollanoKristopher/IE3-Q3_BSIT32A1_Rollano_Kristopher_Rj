namespace BowlingApi.Services;

public class ScoringService : IScoringService
{
    private const int Frames = 10;

    public void ValidateFrame(int frameNumber, string scoreText)
    {
        // Parsing throws ArgumentException on any invalid input.
        ParseFrame(frameNumber, scoreText);
    }

    public int ComputeTotal(IReadOnlyList<string> frameScoreTexts)
    {
        if (frameScoreTexts.Count != Frames)
            throw new ArgumentException($"Exactly {Frames} frames are required.");

        var rolls = new List<int>();
        var frameStart = new int[Frames];
        int framesEntered = 0;

        for (int f = 0; f < Frames; f++)
        {
            var text = frameScoreTexts[f]?.Trim() ?? string.Empty;
            if (text.Length == 0) break;

            frameStart[f] = rolls.Count;
            rolls.AddRange(ParseFrame(f + 1, text));
            framesEntered++;
        }

        int total = 0;
        for (int f = 0; f < framesEntered; f++)
        {
            int i = frameStart[f];

            if (f == Frames - 1)
            {
                // 10th frame: every roll it contains counts.
                for (int r = i; r < rolls.Count; r++)
                    total += rolls[r];
                break;
            }

            if (rolls[i] == 10)
            {
                // Strike needs the next two rolls before it can be scored.
                if (i + 2 >= rolls.Count) break;
                total += 10 + rolls[i + 1] + rolls[i + 2];
            }
            else if (rolls[i] + rolls[i + 1] == 10)
            {
                // Spare needs the next roll before it can be scored.
                if (i + 2 >= rolls.Count) break;
                total += 10 + rolls[i + 2];
            }
            else
            {
                total += rolls[i] + rolls[i + 1];
            }
        }

        return total;
    }

    // Parses a single frame's text into its rolls and validates the rules.
    // Returns the pin count of each roll.
    private static List<int> ParseFrame(int frameNumber, string scoreText)
    {
        var text = (scoreText ?? string.Empty).Trim();
        if (text.Length == 0)
            throw new ArgumentException($"Frame {frameNumber} has no score.");

        var tokens = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return frameNumber < Frames
            ? ParseNormalFrame(frameNumber, tokens)
            : ParseTenthFrame(frameNumber, tokens);
    }

    private static List<int> ParseNormalFrame(int frameNumber, string[] tokens)
    {
        // Strike: "X"
        if (tokens.Length == 1 && tokens[0] == "X")
            return new List<int> { 10 };

        // Open or spare: two tokens, "a b" or "a /"
        if (tokens.Length == 2)
        {
            int first = ParsePins(frameNumber, tokens[0]);

            if (tokens[1] == "/")
            {
                if (first == 10)
                    throw new ArgumentException($"Frame {frameNumber}: a spare cannot follow a strike.");

                // "0 /" is a valid spare, so first roll 0 is allowed here.
                return new List<int> { first, 10 - first };
            }

            int second = ParsePins(frameNumber, tokens[1]);
            if (first + second >= 10)
                throw new ArgumentException($"Frame {frameNumber}: open frame must total less than 10.");

            return new List<int> { first, second };
        }

        throw new ArgumentException($"Frame {frameNumber}: expected 'X', 'a b', or 'a /'.");
    }

    private static List<int> ParseTenthFrame(int frameNumber, string[] tokens)
    {
        if (tokens.Length == 2 && tokens[0] == "X")
            throw new ArgumentException($"Frame {frameNumber}: a strike needs two bonus rolls.");

        // Possible shapes: "a b" (open), "a / c" (spare + bonus), "X b c" (strike + two bonus).
        // Only complete strings are accepted, so partial forms like "X 5" are rejected.
        if (tokens.Length == 2 && tokens[1] != "/")
        {
            int first = ParsePins(frameNumber, tokens[0]);
            int second = ParsePins(frameNumber, tokens[1]);
            if (first + second >= 10)
                throw new ArgumentException($"Frame {frameNumber}: open frame must total less than 10.");
            return new List<int> { first, second };
        }

        if (tokens.Length == 3)
        {
            if (tokens[0] == "X")
            {
                // Strike, then two bonus rolls. Each bonus roll is 0..10 and resets pins.
                return new List<int> { 10, ParsePins(frameNumber, tokens[1]), ParsePins(frameNumber, tokens[2]) };
            }

            if (tokens[1] == "/")
            {
                // Spare, then one bonus roll.
                int first = ParsePins(frameNumber, tokens[0]);
                int bonus = ParsePins(frameNumber, tokens[2]);
                return new List<int> { first, 10 - first, bonus };
            }
        }

        throw new ArgumentException($"Frame {frameNumber}: expected 'a b', 'a / c', or 'X b c'.");
    }

    private static int ParsePins(int frameNumber, string token)
    {
        if (token == "X")
            return 10;

        if (!int.TryParse(token, out int pins) || pins < 0 || pins > 10)
            throw new ArgumentException($"Frame {frameNumber}: '{token}' is not a valid pin count.");

        return pins;
    }
}