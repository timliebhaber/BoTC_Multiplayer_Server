using System.Numerics;
using BotC_Server.Assets.Enumerations;

namespace BotC_Server.Handlers;

public class GameState
{
    // Information about Gamestate
    public int PlayerTurn { get; set; }
    public bool IsGameOver { get; set; }
    
    // Information about the board
    public Dictionary<Vector2, tileEnum> Tiles { get; set; }
    public Vector2 EyePosition { get; set; }
    public int[] Eye { get; }
    
    // Information about Players
    public PlayerState[] PlayerStates { get; set; }
    public BoardState[] BoardStates { get; set; }
    public Dictionary<int, List<cardEnum>> PlayerCards { get; set; }

    // Positions of players 
    public Dictionary<int, Vector2> PlayerPositions { get; set; }
    public Dictionary<int, directionEnum> PlayerDirections { get; set; }
    public Dictionary<int, Vector2> ObjectPositions { get; set; }
    

    public GameState()
    { 
        IsGameOver = false;
        PlayerTurn = 0;
        PlayerStates = new PlayerState[]{};
        BoardStates = new BoardState[]{};
        PlayerCards = new Dictionary<int, List<cardEnum>>();
        PlayerPositions = new Dictionary<int, Vector2>();
        Eye = new int[] {};
        
        PlayerDirections = new Dictionary<int, directionEnum>();
        ObjectPositions = new Dictionary<int, Vector2>();
    }
}