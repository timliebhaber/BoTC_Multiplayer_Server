using System.Numerics;
using BotC_Server.Assets.Enumerations;
using BotC_Server.Handlers;
using BotC_Server.Handlers.Gameboard;
using Newtonsoft.Json.Linq;
using EventHandler = BotC_Server.Handlers.EventHandler;

namespace BotC_Server.Tests;
using Xunit;

public class GameSessionTest
{
    public GameSessionTest() {}

    [Fact]
    public void CollectCheckpointTest()
    {
        // Arrange
        var testGameState = new GameState();
        int playerCount = 4;
        var testPlayerSequence = new int[] { 4, 3, 1, 2 };
        var testPlayerCheckpoints = new int[] { 0, 2, 2, 0 };
        var testPlayerPositions = new int[][]
            { new int[] { 5, 2 }, new int[] { 0, 6 }, new int[] { 7, 1 }, new int[] { 2, 3 } };
        var testPlayerDirections = new directionEnum[]
            { directionEnum.SOUTH, directionEnum.EAST, directionEnum.EAST, directionEnum.WEST };
        var testPlayerLembas = new int[] { 2, 0, 4, 1 };

        // Expected values
        var expectedPlayerLembas = new int[] { 8, 0, 5, 1 };
        var expectedPlayerCheckpoints = new int[] { 1, 2, 3, 0 };
        var expectedPlayerPositions = new int[][]
            { new int[] { 5, 2 }, new int[] { 0, 6 }, new int[] { 7, 1 }, new int[] { 2, 3 } };
        var expectedPlayerDirections = new directionEnum[]
            { directionEnum.SOUTH, directionEnum.EAST, directionEnum.EAST, directionEnum.WEST };

        // Create player entities
        var testPlayers = new List<PlayerState>();
        for (int i = 0; i < playerCount; i++)
        {
           testPlayers.Add(new PlayerState(null, testPlayerPositions[i], null, testPlayerDirections[i],
                characterEnum.FRODO + i, 3, testPlayerLembas[i], 0, testPlayerCheckpoints[i], null, testPlayerSequence[i]));
        }

        GameSession._playerStates = testPlayers;
        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfigLembaTest1.json");
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testBoardloader = new GameBoard(testBoardConfigString);
        var testGameConfig = new GameConfig(testGameConfigString);
        GameSession.Configure(testGameConfig, testBoardloader, testPlayers);

        //        GameSession.PlayersToJArray(testPlayers);
        GameSession.CheckCheckpoints();
        Assert.Equal(expectedPlayerCheckpoints[0], testPlayers[0].reachedCheckpoints);
        Assert.Equal(expectedPlayerCheckpoints[1], testPlayers[1].reachedCheckpoints);
        Assert.Equal(expectedPlayerCheckpoints[2], testPlayers[2].reachedCheckpoints);
    }
    
    [Fact]
    //Checks if a win condition triggers the GameEnd-Message
    public void WinTest()
    {
        // Arrange
        var testGameState = new GameState();
        int playerCount = 4;
        var testPlayerSequence = new int[] { 4, 3, 1, 2 };
        var testPlayerCheckpoints = new int[] { 0, 2, 2, 0 };
        var testPlayerPositions = new int[][]
            { new int[] { 5, 2 }, new int[] { 0, 6 }, new int[] { 7, 1 }, new int[] { 2, 3 } };
        var testPlayerDirections = new directionEnum[]
            { directionEnum.SOUTH, directionEnum.EAST, directionEnum.EAST, directionEnum.WEST };
        var testPlayerLembas = new int[] { 2, 0, 4, 1 };

        // Expected values
        var expectedPlayerLembas = new int[] { 8, 0, 5, 1 };
        var expectedPlayerCheckpoints = new int[] { 1, 2, 3, 0 };
        var expectedPlayerPositions = new int[][]
            { new int[] { 5, 2 }, new int[] { 0, 6 }, new int[] { 7, 1 }, new int[] { 2, 3 } };
        var expectedPlayerDirections = new directionEnum[]
            { directionEnum.SOUTH, directionEnum.EAST, directionEnum.EAST, directionEnum.WEST };

        // Create player entities
        var testPlayers = new List<PlayerState>();
        for (int i = 0; i < playerCount; i++)
        {
           testPlayers.Add(new PlayerState(null, testPlayerPositions[i], null, testPlayerDirections[i],
                characterEnum.FRODO + i, 3, testPlayerLembas[i], 0, testPlayerCheckpoints[i], null, testPlayerSequence[i]));
        }

        GameSession._playerStates = testPlayers;
        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfigLembaTest1.json");
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testBoardloader = new GameBoard(testBoardConfigString);
        var testGameConfig = new GameConfig(testGameConfigString);
        GameSession.Configure(testGameConfig, testBoardloader, testPlayers);
        GameSession.CheckCheckpoints();
        
        // Assert.Equal(true, GameSession.CheckWin(testPlayers));

    }
}