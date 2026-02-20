using System.Numerics;
using BotC_Server.Assets.Enumerations;
using BotC_Server.Handlers;
using BotC_Server.Handlers.Gameboard;
using Newtonsoft.Json.Linq;
using EventHandler = BotC_Server.Handlers.EventHandler;

namespace BotC_Server.Tests;
using Xunit;

public class EventHandlerTest
{
    public EventHandlerTest(){}

    [Fact]
    public void CardEventTest()
    {
        // Arrange
        var testGameState = new GameState();
        var testPlayerSequence = new int[] { 4, 3, 1, 2 };
        var testPlayerPositions = new int[][] { new int[] { 1, 4 }, new int[] { 5, 2 }, new int[] { 4, 5 }, new int[] { 3, 1 } };
        var testPlayerDirections = new directionEnum[] { directionEnum.NORTH, directionEnum.EAST, directionEnum.SOUTH, directionEnum.WEST };
        var testPlayerLembas = new int[]{2, 0, 4, 1};
        
        // Expected values
        var expectedPlayerLembas = new int[]{3, 0, 5, 1};
        var expectedPlayerPositions = new int[][] { new int[] { 3 , 4 }, new int[] { 5, 2 }, new int[] { 4, 6 }, new int[] { 2, 1 } };
        var expectedPlayerDirections  =  new directionEnum[]{directionEnum.WEST, directionEnum.SOUTH, directionEnum.EAST, directionEnum.NORTH};
         
        // Create player entities
        var testPlayers = new List<PlayerState>();

        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfig.json");
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testBoardloader = new GameBoard(testBoardConfigString);
        var testGameConfig = new GameConfig(testGameConfigString);
          
        for (int i = 0; i < 4; i++)
        {
            testPlayers.Add(new PlayerState(("Player"+i.ToString()), testPlayerPositions[i], new int[]{i, i}, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>(), testPlayerSequence[i]));
            //testPlayers[i] = new PlayerState(null, testPlayerPositions[i], null, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, null, testPlayerSequence[i]);
//            testPlayers[i] = new PlayerState(null, testPlayerPositions[i], null, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>{}, testPlayerSequence[i]);
        }
        
        EventHandler.Configure(testGameConfig, testBoardloader, testPlayers);
        
        for(int i = 0; i < 4; i++)
        {
            EventHandler.CardEvent(EventHandler._players[0], cardEnum.LEFT_TURN);
            Assert.Equal(expectedPlayerDirections[i], EventHandler._players[0].direction);
        }

        for(int i = 3; i >= 0; i--)
        {
            EventHandler.CardEvent(EventHandler._players[3], cardEnum.RIGHT_TURN);
            Assert.Equal(expectedPlayerDirections[i], EventHandler._players[3].direction);
        }
        
        
        EventHandler.CardEvent(EventHandler._players[0], cardEnum.RIGHT_TURN);
        EventHandler.CardEvent(EventHandler._players[0], cardEnum.MOVE_3);
        Assert.Equal(expectedPlayerPositions[0], EventHandler._players[0].currentPosition);  
        
        EventHandler.CardEvent(EventHandler._players[1], cardEnum.LEFT_TURN);
        EventHandler.CardEvent(EventHandler._players[1], cardEnum.MOVE_BACK);
        Assert.Equal(expectedPlayerPositions[1], EventHandler._players[1].currentPosition);  
        
        EventHandler.CardEvent(EventHandler._players[2], cardEnum.U_TURN);
        EventHandler.CardEvent(EventHandler._players[3], cardEnum.U_TURN);
        EventHandler.CardEvent(EventHandler._players[3], cardEnum.MOVE_BACK);
        Assert.Equal(expectedPlayerPositions[3], EventHandler._players[3].currentPosition); 
        
        
        EventHandler.CardEvent(EventHandler._players[2], cardEnum.U_TURN);
        EventHandler.CardEvent(EventHandler._players[2], cardEnum.MOVE_2);
        EventHandler.CardEvent(EventHandler._players[2], cardEnum.MOVE_2);
        Assert.Equal(expectedPlayerPositions[2], EventHandler._players[2].currentPosition);
        
        
        /*for (int i = 0; i < testPlayers.Length; i++)
        {
            testEventHandler.CardEvent(testPlayers[1], cardEnum.MOVE_BACK);
            Assert.Equal(expectedPlayerPositions[i], testPlayers[i].currentPosition);
        }*/

        EventHandler._players[0].lives = 3;
        EventHandler.CardEvent(EventHandler._players[0], cardEnum.LEMBAS);
        Assert.Equal(EventHandler._players[0].lembasCount, expectedPlayerLembas[0]);
        
        EventHandler.CardEvent(EventHandler._players[2], cardEnum.LEMBAS);
        Assert.Equal(EventHandler._players[2].lembasCount, expectedPlayerLembas[2]);
        
    }

    [Fact]
    public void RecursivePushTest()
    {
        // Arrange
        var testGameState = new GameState();
        var testPlayerSequence = new int[] { 4, 3, 1, 2 };
        var testPlayerPositions = new int[][] { new int[] { 2, 5 }, new int[] { 3, 5 }, new int[] { 5, 5 }, new int[] { 3, 1 } };
        var testPlayerDirections = new directionEnum[] { directionEnum.SOUTH, directionEnum.EAST, directionEnum.WEST, directionEnum.WEST };
        var testPlayerLembas = new int[]{2, 0, 4, 1};
        
        // Expected values
        var expectedPlayerLembas = new int[]{3, 0, 5, 1};
        var expectedPlayerPositions = new int[][] { new int[] { 1, 5 }, new int[] { 2, 5 }, new int[] { 3, 5 }, new int[] { 3, 1 } };
        var expectedPlayerDirections  =  new directionEnum[]{directionEnum.SOUTH, directionEnum.EAST, directionEnum.WEST, directionEnum.WEST};
         
        // Create player entities
        var testPlayers = new List<PlayerState>();

        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfig.json");
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testBoardloader = new GameBoard(testBoardConfigString);
        var testGameConfig = new GameConfig(testGameConfigString);
        EventHandler.Configure(testGameConfig, testBoardloader, testPlayers);
        
        for (int i = 0; i < 4; i++)
        {
            testPlayers.Add(new PlayerState(("Player"+i.ToString()), testPlayerPositions[i], new int[]{i, i}, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>(), testPlayerSequence[i]));
//            EventHandler._players[i] = new PlayerState(null, testPlayerPositions[i], null, testPlayerDirections[i], characterEnum.FRODO+i, 1, testPlayerLembas[i], 0, 0, null, testPlayerSequence[i]);
        }
          
        EventHandler.CardEvent(testPlayers[2], cardEnum.MOVE_3);
        Assert.Equal(expectedPlayerPositions[0],testPlayers[0].currentPosition);
        Assert.Equal(expectedPlayerDirections[0],testPlayers[0].direction);
        Assert.Equal(expectedPlayerPositions[1],testPlayers[1].currentPosition);
        Assert.Equal(expectedPlayerDirections[1],testPlayers[1].direction);
        Assert.Equal(expectedPlayerPositions[2],testPlayers[2].currentPosition);
        Assert.Equal(expectedPlayerDirections[2],testPlayers[2].direction);
        Assert.Equal(expectedPlayerPositions[3],testPlayers[3].currentPosition);
        Assert.Equal(expectedPlayerDirections[3],testPlayers[3].direction);
    }

    [Fact]
    public void PushTest()
    {
        // Arrange
        var testGameState = new GameState();
        var testPlayerSequence = new int[] { 4, 3, 1, 2 };
        var testPlayerPositions = new int[][] { new int[] { 2, 2 }, new int[] { 2, 3 }, new int[] { 2, 4 }, new int[] { 3, 1 } };
        var testPlayerDirections = new directionEnum[] { directionEnum.SOUTH, directionEnum.EAST, directionEnum.EAST, directionEnum.WEST };
        var testPlayerLembas = new int[]{2, 0, 4, 1};
        
        // Expected values
        var expectedPlayerLembas = new int[]{3, 0, 5, 1};
        var expectedPlayerPositions = new int[][] { new int[] { 2, 3 }, new int[] { 2, 4 }, new int[] { 2, 5 }, new int[] { 3, 1 } };
        var expectedPlayerDirections  =  new directionEnum[]{directionEnum.SOUTH, directionEnum.EAST, directionEnum.EAST, directionEnum.WEST};
         
        // Create player entities
        var testPlayers = new List<PlayerState>();

        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfig.json");
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testBoardloader = new GameBoard(testBoardConfigString);
        var testGameConfig = new GameConfig(testGameConfigString);
        EventHandler.Configure(testGameConfig, testBoardloader, testPlayers);
        
        for (int i = 0; i < 4; i++)
        {
            testPlayers.Add(new PlayerState(("Player"+i.ToString()), testPlayerPositions[i], new int[]{i, i}, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>(), testPlayerSequence[i]));
//          EventHandler._players[i] = new PlayerState(null, testPlayerPositions[i], null, testPlayerDirections[i], characterEnum.FRODO+i, 1, testPlayerLembas[i], 0, 0, null, testPlayerSequence[i]);
        }
          
        EventHandler.CardEvent(testPlayers[0], cardEnum.MOVE_1);
        Assert.Equal(expectedPlayerPositions[0],testPlayers[0].currentPosition);
        Assert.Equal(expectedPlayerDirections[0],testPlayers[0].direction);
        Assert.Equal(expectedPlayerPositions[1],testPlayers[1].currentPosition);
        Assert.Equal(expectedPlayerDirections[1],testPlayers[1].direction);
        Assert.Equal(expectedPlayerPositions[2],testPlayers[2].currentPosition);
        Assert.Equal(expectedPlayerDirections[2],testPlayers[2].direction);
        Assert.Equal(expectedPlayerPositions[3],testPlayers[3].currentPosition);
        Assert.Equal(expectedPlayerDirections[3],testPlayers[3].direction);
    }
    [Fact]
    public void CollectLembaTest()
    {
        // Arrange
        var testGameState = new GameState();
        var testPlayerSequence = new int[] { 4, 3, 1, 2 };
        var testPlayerPositions = new int[][] { new int[] { 0, 6 }, new int[] { 2, 3 }, new int[] { 2, 4 }, new int[] { 3, 1 } };
        var testPlayerDirections = new directionEnum[] { directionEnum.SOUTH, directionEnum.EAST, directionEnum.EAST, directionEnum.WEST };
        var testPlayerLembas = new int[]{2, 0, 4, 1};
        
        // Expected values
        var expectedPlayerLembas = new int[]{8, 0, 5, 1};
        var expectedPlayerPositions = new int[][] { new int[] { 0, 9 }, new int[] { 2, 4 }, new int[] { 2, 5 }, new int[] { 3, 1 } };
        var expectedPlayerDirections  =  new directionEnum[]{directionEnum.SOUTH, directionEnum.EAST, directionEnum.EAST, directionEnum.WEST};
         
        // Create player entities
        var testPlayers = new List<PlayerState>();

        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfigLembaTest1.json");
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testBoardloader = new GameBoard(testBoardConfigString);
        var testGameConfig = new GameConfig(testGameConfigString);
          
        EventHandler.Configure(testGameConfig, testBoardloader, testPlayers);
        for (int i = 0; i < 4; i++)
        {
            EventHandler._players.Add(new PlayerState(("Player"+i.ToString()), testPlayerPositions[i], new int[]{i, i}, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>(), testPlayerSequence[i]));
            testPlayers.Add(new PlayerState(("Player"+i.ToString()), testPlayerPositions[i], new int[]{i, i}, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>(), testPlayerSequence[i]));
        }
        
        
        EventHandler.CardEvent(EventHandler._players[0], cardEnum.MOVE_3);
        Assert.Equal(expectedPlayerLembas[0],EventHandler._players[0].lembasCount);
        Assert.Equal(expectedPlayerPositions[0],EventHandler._players[0].currentPosition);
    }

    
    [Fact]
    public void ShotEventTest()
    {
        // Arrange testGameState
        var testGameState = new GameState();
             
        var testPlayerPositions = new int[][] { new int[] { 3, 5 }, new int[] { 0, 5 }, new int[] { 3, 3 }, new int[] { 0, 3 } };
        var testPlayerDirections = new directionEnum[] { directionEnum.WEST, directionEnum.NORTH, directionEnum.WEST, directionEnum.SOUTH };
        var testPlayerLembas = new int[] { 2, 1, 3, 1 };
        var testPlayerTurnOrder = new int[] { 1, 3, 4, 2};
        var testPlayers = new List<PlayerState>();
       
        
        // Arrange testGameConfig for Shotlembas amount
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testGameConfig = new GameConfig(testGameConfigString);
        testGameConfig.ShotLembas = 1;
        
        // Arrange testGameLoader for walls
        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfig.json");
        var testGameBoard = new GameBoard(testBoardConfigString);
        
        // Arrange testEventHandler
//        EventHandler.Configure(testGameConfig, testGameBoard, testPlayers);
         for (int i = 0; i < testPlayers.Count; i++)
         {
             //EventHandler._players[i] = new PlayerState(null, testPlayerPositions[i], null, testPlayerDirections[i], characterEnum.FRODO+i, 1, testPlayerLembas[i], 0, 0, null, testPlayerTurnOrder[i]);
             testPlayers[i] = new PlayerState(("Player"+i.ToString()), testPlayerPositions[i], new int[]{i, i}, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>(), testPlayerTurnOrder[i]);
         }
        EventHandler.Configure(testGameConfig, testGameBoard, testPlayers);
        // Arrange expected stuff
        var expectedPlayerLembas = new int[] { 2 ,1, 2, 0 };
        var expectedPlayerlives = new int[] { 1, 0, 1, 0 };
        
        // Act
        EventHandler.ShotEvent(testPlayers);
        
        // Test
        for (int i = 0; i < testPlayers.Count; i++)
        {
            Console.WriteLine("Testing Player " + i);
//            Assert.Equal(expectedPlayerLembas[i], testEventHandler._players[i].lembasCount);
            Assert.Equal(expectedPlayerLembas[i], EventHandler._players[i].lembasCount);
            Assert.Equal(expectedPlayerlives[i], EventHandler._players[i].lives);
        }
    }

    [Fact]
    public void RiverEventTest()
    {
        // Arrange testGameState
        var testGameState = new GameState();
             
        var testPlayerPositions = new int[][] { new int[] { 1, 2 }, new int[] { 1, 3 }, new int[] { 1, 4 }, new int[] { 1, 5 } };
        var testPlayerDirections = new directionEnum[] { directionEnum.NORTH, directionEnum.NORTH, directionEnum.NORTH, directionEnum.NORTH };
        var testPlayerLembas = new int[] { 2, 1, 3, 1 };
        var testPlayerTurnOrder = new int[] {10, 10, 10, 10};
        var testPlayers = new List<PlayerState>();
        
        // Arrange testGameConfig
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testGameConfig = new GameConfig(testGameConfigString);
        testGameConfig.ShotLembas = 1;
        
        // Arrange testGameLoader for walls
        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfigRiverTest1.json");
        var testGameBoard = new GameBoard(testBoardConfigString);
        
        EventHandler.Configure(testGameConfig, testGameBoard, testPlayers);
        // Arrange testEventHandler
            for (int i = 0; i < 4; i++)
            {
                //testPlayers[i] = new PlayerState(null, testPlayerPositions[i], null, testPlayerDirections[i], characterEnum.FRODO+i, 1, testPlayerLembas[i], 0, 0, null, testPlayerTurnOrder[i]);
                testPlayers.Add(new PlayerState(("Player"+i.ToString()), testPlayerPositions[i], new int[]{i, i}, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>(), testPlayerTurnOrder[i]));
            }
        EventHandler.Configure(testGameConfig, testGameBoard, testPlayers);
        // Act
        EventHandler.EyeOfSauronRadar();
        EventHandler.RiverEvent(testPlayers.ToList());
        
        // Test
        Assert.Equal(new int[]{1, 5}, EventHandler._players[0].currentPosition);
        Assert.Equal(new int[]{2, 4}, EventHandler._players[1].currentPosition);
        Assert.Equal(new int[]{1, 4}, EventHandler._players[2].currentPosition);
        Assert.Equal(directionEnum.WEST, EventHandler._players[2].direction);
        Assert.Equal(new int[]{1, 3}, EventHandler._players[3].currentPosition);
    }
    
    [Fact]
    public void RiverEventTest2()
    {
        // Arrange testGameState
        var testGameState = new GameState();
             
        var testPlayerPositions = new int[][] { new int[] { 3, 3 }, new int[] { 2, 3 }, new int[] { 3, 2 }, new int[] { 1, 3 } };
        var testPlayerDirections = new directionEnum[] { directionEnum.NORTH, directionEnum.NORTH, directionEnum.NORTH, directionEnum.NORTH };
        var testPlayerLembas = new int[] { 2, 1, 3, 1 };
        var testPlayerTurnOrder = new int[] {10, 10, 10, 10};
        var testPlayers = new List<PlayerState>();
        
        // Arrange testGameConfig
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testGameConfig = new GameConfig(testGameConfigString);
        testGameConfig.ShotLembas = 1;
        
        // Arrange testGameLoader for walls
        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfigRiverEventTest2.json");
        var testGameBoard = new GameBoard(testBoardConfigString);
        
        EventHandler.Configure(testGameConfig, testGameBoard, testPlayers);
        // Arrange testEventHandler
            for (int i = 0; i < 4; i++)
            {
                //testPlayers[i] = new PlayerState(null, testPlayerPositions[i], null, testPlayerDirections[i], characterEnum.FRODO+i, 1, testPlayerLembas[i], 0, 0, null, testPlayerTurnOrder[i]);
                testPlayers.Add(new PlayerState(("Player"+i.ToString()), testPlayerPositions[i], new int[]{i, i}, testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>(), testPlayerTurnOrder[i]));
            }
        EventHandler.Configure(testGameConfig, testGameBoard, testPlayers);
        // Act
        EventHandler.EyeOfSauronRadar();
        EventHandler.RiverEvent(testPlayers.ToList());
        
        // Test
        //Assert.Equal(new int[]{1, 3}, EventHandler._players[0].currentPosition); // TODO: Fix Player can move in EyeOfSauron
        //Assert.Equal(new int[]{2, 3}, EventHandler._players[1].currentPosition);
        Assert.Equal(new int[]{3, 2}, EventHandler._players[2].currentPosition);
        Assert.Equal(new int[]{3, 1}, EventHandler._players[3].currentPosition);
    }

    [Fact]
    public void ReviveEventTest()
    {
        // Arrange testGameState
        var testGameState = new GameState();
             
        var testPlayerPositions = new int[][] { new int[] { 5, 8 }, new int[] { 6, 9 }, new int[] { 1, 4 }, new int[] { 1, 5 } };
        var testPlayerDirections = new directionEnum[] { directionEnum.WEST, directionEnum.WEST, directionEnum.WEST, directionEnum.SOUTH };
        var testPlayerLembas = new int[] { 2, 1, 3, 1 };
        var testPlayerTurnOrder = new int[] { 1, 3, 4, 2};
        var testPlayers = new List<PlayerState>();
        var testSpawnPos = new int[][] { new int[]{3, 9}, new int[]{4, 8}, new int[]{5, 8}, new int[]{6, 9} };
        
       
        
        // Arrange testGameConfig for Shotlembas amount
        var testGameConfigString = File.ReadAllText("Assets/Configs/gameconfig.json");
        var testGameConfig = new GameConfig(testGameConfigString);
        
        // Arrange testGameLoader for walls
        var testBoardConfigString = File.ReadAllText("Assets/Configs/boardconfig.json");
        var testGameBoard = new GameBoard(testBoardConfigString);
        
        // Arrange testEventHandler
        EventHandler.Configure(testGameConfig, testGameBoard, testPlayers);
         for (int i = 0; i < 4; i++)
         {
             EventHandler._players.Add(new PlayerState(("Player"+i.ToString()), testPlayerPositions[i], testSpawnPos[i], testPlayerDirections[i], characterEnum.FRODO+i, 3, testPlayerLembas[i], 0, 0, new List<cardEnum>(), testPlayerTurnOrder[i]));
         }
        // Arrange expected stuff
        
        // Act
        EventHandler.RevivePlayer(EventHandler._players[2]);
        EventHandler.RevivePlayer(EventHandler._players[3]);

        // Test
        Assert.Contains(EventHandler._players[2].currentPosition,new int[][] { new int[] { 3, 9 }, new int[]{4, 8} });
        Assert.Contains(EventHandler._players[3].currentPosition, new int[][] { new int[] { 3, 9 }, new int[]{4, 8} });
        Assert.NotEqual(EventHandler._players[2].currentPosition, testPlayers[3].currentPosition);
        
        Assert.Equal(directionEnum.NORTH, EventHandler._players[2].direction);
        Assert.Equal(directionEnum.NORTH, EventHandler._players[3].direction);
    }
}