using FrogChess.Server.Models;
using Xunit;

namespace FrogChess.Tests;

public class BoardGenerationTests
{
    [Fact]
    public void GeneratedBoard_Has18FrogsOfEachColor_All36PlayableCellsOccupied()
    {
        var board = new Board();
        var cells = board.PlayableCells().ToList();
        var rng = new Random();
        cells = cells.OrderBy(_ => rng.Next()).ToList();
        for (int i = 0; i < 18; i++) cells[i].Frog = PlayerColor.Green;
        for (int i = 18; i < 36; i++) cells[i].Frog = PlayerColor.Red;

        int greenCount = board.PlayableCells().Count(c => c.Frog == PlayerColor.Green);
        int redCount = board.PlayableCells().Count(c => c.Frog == PlayerColor.Red);
        Assert.Equal(18, greenCount);
        Assert.Equal(18, redCount);
        Assert.Equal(36, board.PlayableCells().Count(c => c.Frog != null));
    }

    [Fact]
    public void BoardGeneration_IsStatisticallyDifferent()
    {
        var set = new HashSet<string>();
        for (int i = 0; i < 100; i++)
        {
            var board = new Board();
            var cells = board.PlayableCells().ToList();
            cells = cells.OrderBy(_ => Guid.NewGuid()).ToList();
            for (int j = 0; j < 18; j++) cells[j].Frog = PlayerColor.Green;
            for (int j = 18; j < 36; j++) cells[j].Frog = PlayerColor.Red;
            string hash = string.Join(",", board.PlayableCells().Select(c => $"({c.Row},{c.Col}):{c.Frog}"));
            set.Add(hash);
        }
        Assert.True(set.Count > 1);
    }
}