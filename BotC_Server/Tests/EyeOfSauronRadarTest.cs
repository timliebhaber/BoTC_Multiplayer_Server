using BotC_Server.Assets.Enumerations;
using BotC_Server.Handlers;
using BotC_Server.Handlers.Gameboard;
using EventHandler = BotC_Server.Handlers.EventHandler;

namespace BotC_Server.Tests;
using Xunit;

public class EyeOfSauronRadarTest
{
    public EyeOfSauronRadarTest()
    {
    }

    [Fact]
    public void Test1()
    {
        // Arrange testGameState
        var testGameState = new GameState();
             
        var testPlayerPositions = new int[][] { new int[] { 3, 5 }, new int[] { 0, 5 }, new int[] { 3, 3 }, new int[] { 0, 3 } };
        var testPlayerDirections = new directionEnum[] { directionEnum.WEST, directionEnum.NORTH, directionEnum.WEST, directionEnum.SOUTH };
        var testPlayerLembas = new int[] { 2, 1, 3, 1 };
        var testPlayerturnOrder = new int[] {10, 10, 10, 10};
        var testPlayers = new List<PlayerState>();
        
        // Arrange testGameConfig
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testGameConfig = new GameConfig(testGameConfigString);
        testGameConfig.ShotLembas = 1;
        
        // Arrange testGameLoader for walls
        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfig.json");
        var testGameBoard = new GameBoard(testBoardConfigString);
        
        // Arrange testEventHandler
        
        for (int i = 0; i < 4; i++)
        {
            String name = i.ToString();
            testPlayers.Add(new PlayerState(name, testPlayerPositions[i], null, testPlayerDirections[i], characterEnum.FRODO+i, 1, testPlayerLembas[i], 0, 0, null, testPlayerturnOrder[i]));
        }
        
        EventHandler.Configure(testGameConfig, testGameBoard, testPlayers);
        
        // Act
        EventHandler.EyeOfSauronRadar();
        
        // Test
        Assert.Equal("0", EventHandler._players[0].playerName);
        Assert.Equal(1, EventHandler._players[0].turnOrder);
        
        Assert.Equal("2", EventHandler._players[1].playerName);
        Assert.Equal(2, EventHandler._players[1].turnOrder);
        
        Assert.Equal("1", EventHandler._players[2].playerName);
        Assert.Equal(3, EventHandler._players[2].turnOrder);
        
        Assert.Equal("3", EventHandler._players[3].playerName);
        Assert.Equal(4, EventHandler._players[3].turnOrder);
    }

    [Fact]
    public void Test2()
    {
        // Arrange testGameState
        var testGameState = new GameState();
             
        var testPlayerPositions = new int[][] { new int[] { 6, 3 }, new int[] { 5, 2 }, new int[] { 8, 5 }, new int[] { 7, 4 } , new int[] { 4, 3 } , new int[] { 3, 4 } , new int[] { 2, 5 } , new int[] { 3, 6 } , new int[] { 4, 7 } , new int[] { 5, 8 }, new int[] { 6, 7 }, new int[] { 7, 6 }};
        var testPlayerturnOrder = new int[] {10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10};
        var testPlayers = new List<PlayerState>();
        
        for (int i = 0; i < 12; i++)
        {
            String name = i.ToString();
            testPlayers.Add(new PlayerState(name, testPlayerPositions[i], null, directionEnum.EAST, characterEnum.FRODO+i, 1, 0, 0, 0, null, testPlayerturnOrder[i]));
        }
        
        // Arrange testGameConfig
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testGameConfig = new GameConfig(testGameConfigString);
        testGameConfig.ShotLembas = 1;
        
        // Arrange testGameLoader for walls
        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfigEyeOfSauronRadarTest.json");
        var testGameBoard = new GameBoard(testBoardConfigString);
        
        // Arrange testEventHandler
        EventHandler.Configure(testGameConfig, testGameBoard, testPlayers);
        
        // Arrange expected stuff
        var expectedplayerName = new int[] { 1, 0, 3, 2, 11, 10, 9, 8, 7, 6, 5, 4 };
            
        // Act
        EventHandler.EyeOfSauronRadar();
        
        // Test
        for (int i = 0; i < 12; i++)
        {
            Assert.Equal(i + 1, EventHandler._players[i].turnOrder);
            Assert.Equal(expectedplayerName[i].ToString(), EventHandler._players[i].playerName);
        }
    }
}     