using BowlingApi.Services;
using Xunit;

namespace BowlingApi.Tests;

public class ScoringServiceTests
{
    private readonly ScoringService _scoring = new();

    private static List<string> Frames(params string[] frames)
    {
        var list = frames.ToList();
        while (list.Count < 10) list.Add(string.Empty);
        return list;
    }

    [Fact]
    public void Open_frames_sum_their_pins()
    {
        var frames = Frames("7 2", "0 5", "9 0", "1 1", "2 2", "3 3", "4 4", "5 3", "6 2", "0 0");
        // 9 + 5 + 9 + 2 + 4 + 6 + 8 + 8 + 8 + 0 = 59
        Assert.Equal(59, _scoring.ComputeTotal(frames));
    }   

    [Fact]
    public void Spare_adds_the_next_roll()
    {
        // Frame 1: 7 / with next roll 4 scores 14. Frame 2: 4 0 scores 4.
        var frames = Frames("7 /", "4 0");
        Assert.Equal(14 + 4, _scoring.ComputeTotal(frames));
    }

    [Fact]
    public void Strike_adds_the_next_two_rolls()
    {
        // Frame 1: X with 3 4 scores 17. Frame 2: 3 4 scores 7.
        var frames = Frames("X", "3 4");
        Assert.Equal(17 + 7, _scoring.ComputeTotal(frames));
    }

    [Fact]
    public void Zero_then_ten_is_a_spare_not_a_strike()
    {
        var frames = Frames("0 /", "5 0");
        // 0 / with next roll 5 = 15, then 5 0 = 5.
        Assert.Equal(15 + 5, _scoring.ComputeTotal(frames));
    }

    [Fact]
    public void Tenth_frame_spare_counts_its_bonus_roll()
    {
        var frames = Frames("1 1", "1 1", "1 1", "1 1", "1 1", "1 1", "1 1", "1 1", "1 1", "5 / 7");
        // Nine frames of 2 = 18, plus 5 / 7 = 17.
        Assert.Equal(18 + 17, _scoring.ComputeTotal(frames));
    }

    [Fact]
    public void Tenth_frame_strike_scores_30_with_two_strikes()
    {
        var frames = Frames("X", "X", "X", "X", "X", "X", "X", "X", "X", "X X X");
        // Frames 1 through 8 each score 30, frame 9 scores 30 (X X X follows), frame 10 scores 30.
        Assert.Equal(300, _scoring.ComputeTotal(frames));
    }

    [Fact]
    public void Perfect_game_is_300()
    {
        var frames = Frames("X", "X", "X", "X", "X", "X", "X", "X", "X", "X X X");
        Assert.Equal(300, _scoring.ComputeTotal(frames));
    }

    [Fact]
    public void Incomplete_frame_is_not_scored()
    {
        // Frame 1 is complete, frame 2 is blank.
        var frames = Frames("X");
        Assert.Equal(0, _scoring.ComputeTotal(frames));
    }

    [Fact]
    public void Partial_tenth_frame_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => _scoring.ValidateFrame(10, "X 5"));
    }

    [Fact]
    public void Open_frame_cannot_total_ten_or_more()
    {
        Assert.Throws<ArgumentException>(() => _scoring.ValidateFrame(1, "7 4"));
    }
}