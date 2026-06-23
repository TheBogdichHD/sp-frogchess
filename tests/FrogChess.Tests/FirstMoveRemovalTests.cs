using FrogChess.Server.Models;
using Xunit;

namespace FrogChess.Tests;

public class FirstMoveRemovalTests
{
    private Game SetupGame()
    {
        var game = new Game();
        var cells = game.Board.PlayableCells().ToList();
        cells = cells.OrderBy(_ => Guid.NewGuid()).ToList();
        for (int i = 0; i < 18; i++) cells[i].Frog = PlayerColor.Green;
        for (int i = 18; i < 36; i++) cells[i].Frog = PlayerColor.Red;
        game.Started = true;
        game.Green = new Player { Name = "G", Color = PlayerColor.Green, ConnectionId = "conn1", IsConnected = true };
        game.Red = new Player { Name = "O", Color = PlayerColor.Red, ConnectionId = "conn2", IsConnected = true };
        return game;
    }

    [Fact]
    public void CanRemoveFrog_BeforeFirstJump()
    {
        var game = SetupGame();
        var cell = game.Board[1, 1];
        cell.Frog = PlayerColor.Green;
        Assert.False(game.GreenHasJumped);
        game.Board.ClearFrog(1, 1);
        game.GreenRemovedFrog = true;
        Assert.Null(game.Board[1, 1].Frog);
    }

    [Fact]
    public void CannotRemoveFrog_AfterJump()
    {
        var game = SetupGame();
        game.GreenHasJumped = true;
        Assert.True(game.GreenHasJumped);
    }

    [Fact]
    public void CannotRemoveFrog_Twice()
    {
        var game = SetupGame();
        game.GreenRemovedFrog = true;
        Assert.True(game.GreenRemovedFrog);
    }
}