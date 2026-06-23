using FrogChess.Server.Models;
using System.Collections.Concurrent;
using Xunit;

namespace FrogChess.Tests;

public class ConcurrencyTests
{
    [Fact]
    public async Task ConcurrentMoves_DoNotCorruptBoard()
    {
        var board = new Board();
        board.SetFrog(2, 2, PlayerColor.Green);
        board.SetFrog(2, 3, PlayerColor.Red);

        var errors = new ConcurrentBag<string>();
        var tasks = new List<Task>();
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                var path = new List<(int, int)> { (2, 2), (2, 4) };
                var (_, error) = MoveValidation.ValidatePathWithError(board.Clone(), PlayerColor.Green, path);
                if (error != null) errors.Add(error);
            }));
        }
        await Task.WhenAll(tasks);
        Assert.Empty(errors);
        Assert.Equal(PlayerColor.Green, board[2, 2].Frog);
        Assert.Equal(PlayerColor.Red, board[2, 3].Frog);
        Assert.Null(board[2, 4].Frog);
    }
}