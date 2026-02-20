using System.Numerics;
using BotC_Server.Assets.Enumerations;
using BotC_Server.GameLogic.Entities.Gameboard;
using Newtonsoft.Json.Linq;

namespace BotC_Server.Handlers.Gameboard;

public class GameBoard{
    public Tile[,] Tiles { get; set; }

    //verticalWalls[x, y] = true <=> Tile[x, y] has a wall to its right
    public bool[,] VerticalWalls { get; set; }
    
    //horizontalWalls[x, y] = true <=> Tile[x, y] has a wall below it
    public bool[,] HorizontalWalls { get; set; }
    
    public List<Wall> AllWalls { get; set; }
    public string Name;
    public readonly int Height;
    public readonly int Width;
    private int[, ,] Walls;
    public int NumberOfCheckPoints;
    public int[,] checkPoints;
    public List<int[]> spawnFields;
    public List<directionEnum> spawnFieldsDirections;
    public int[] Eye;
    public directionEnum EyeDirection;

    public LembasField[] LembasFields;
    public List<int[]> EagleFields;

    public GameBoard(string boardConfigurationString)
    {
        var boardConfiguration = JObject.Parse(boardConfigurationString);
        try
        {
            //reads name, height and width
            Name = boardConfiguration.GetValue("name").ToObject<string>();
            Height = boardConfiguration.GetValue("height").ToObject<int>();
            Width = boardConfiguration.GetValue("width").ToObject<int>();

            //generates an empty grass board
            Tiles = new Tile[Width, Height];
            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    Tiles[i, j] = new Tile();
                }
            }

            int[] position;
            string direction;

            //sets start fields
            spawnFields = new List<int[]>();
            spawnFieldsDirections = new List<directionEnum>();
            JArray startFields = (JArray) boardConfiguration.GetValue("startFields");
            foreach(JObject field in startFields)
            {
                position = field.GetValue("position").ToObject<int[]>();
                direction = field.GetValue("direction").ToObject<string>();
                Tiles[position[0], position[1]].SetStart(Enum.Parse<directionEnum>(direction));
                spawnFields.Add(new int[]{position[0], position[1]});
                spawnFieldsDirections.Add(Enum.Parse<directionEnum>(direction));
            }

            //sets checkpoints
            checkPoints = boardConfiguration.GetValue("checkPoints").ToObject<int[,]>();
            for (int i = 0; i < checkPoints.GetLength(0); i++)
            {
                Tiles[checkPoints[i, 0], checkPoints[i, 1]].SetCheckPoint(i + 1);
            }

            NumberOfCheckPoints = checkPoints.GetLength(0);

            //sets the eye of sauron
            JObject eye = boardConfiguration.GetValue("eye").ToObject<JObject>();
            position = eye.GetValue("position").ToObject<int[]>();
            direction = eye.GetValue("direction").ToObject<string>();
            Tiles[position[0], position[1]].SetEye(Enum.Parse<directionEnum>(direction));
            Eye = position;
            EyeDirection = Enum.Parse<directionEnum>(direction);
            
            
            //sets holes
            int[,] holes = boardConfiguration.GetValue("holes").ToObject<int[,]>();
            for (int i = 0; i < holes.GetLength(0); i++)
            {
                Tiles[holes[i, 0], holes[i, 1]].SetHole();
            }

            //sets rivers
            JArray riverFields = (JArray) boardConfiguration.GetValue("riverFields");
            foreach(JObject field in riverFields)
            {
                position = field.GetValue("position").ToObject<int[]>();
                direction = field.GetValue("direction").ToObject<string>();
                Tiles[position[0], position[1]].SetRiver(Enum.Parse<directionEnum>(direction));
            }

            // Console.WriteLine("setting walls");
            //sets the walls
            AllWalls = new List<Wall>();
            JArray wallPositions = (JArray)boardConfiguration.GetValue("walls");
            int[, ,] walls = new int[wallPositions.Count,2 ,2];
            int k = 0;
            foreach(JArray wall in wallPositions)
            {
                int l = 0;
                foreach (JArray field in wall)
                {
                    walls[k, l, 0] = field.First.ToObject<int>();
                    walls[k, l, 1] = field.Last.ToObject<int>();
                    l++;
                }
                Wall newWall = new Wall( wall[0].ToObject<int[]>(), wall[1].ToObject<int[]>());
                // Console.WriteLine("adding wall");
                // Console.WriteLine(newWall.Tile1[0] + "," + newWall.Tile1[1]);
                // Console.WriteLine(newWall.Tile2[0] + "," + newWall.Tile2[1]);
                AllWalls.Add(newWall);
                // Console.WriteLine("adding wall");
                k++;
                // Console.WriteLine("adding wall");
            }
            Walls = walls;
            //sets lembas fields
            // Console.WriteLine("Allwalls:");
            // foreach (var allwall in AllWalls)
            // {
               // Console.WriteLine(allwall.Tile1[0]+ "," + allwall.Tile1[1]); 
               // Console.WriteLine(allwall.Tile2[0]+ "," + allwall.Tile2[1]); 
            // }
            BoardState.LembasFields = new int[Width, Height];
            JArray lembasFields = (JArray) boardConfiguration.GetValue("lembasFields");
            LembasFields = lembasFields.ToObject<LembasField[]>();
            foreach(JObject field in lembasFields)
            {
                position = field.GetValue("position").ToObject<int[]>();
                int amount = field.GetValue("amount").ToObject<int>();
                Tiles[position[0], position[1]].SetLembas(amount);
                BoardState.LembasFields[position[0], position[1]] = amount;
            }
            
            //sets EagleFields
            EagleFields = new List<int[]>();
            int[,] Eagles = boardConfiguration.GetValue("eagleFields").ToObject<int[,]>();
            for (int i = 0; i < Eagles.GetLength(0); i++)
            {
                Tiles[Eagles[i, 0], Eagles[i, 1]].SetEagle();
                EagleFields.Add(new int[] {Eagles[i, 0], Eagles[i,1]});
            }
            
            
            generateWallArrays();
            
        }
        catch (System.NullReferenceException)
        {
        }
    }

    public void UpdateLembas(int x, int y)
    {
        LembasFields.First(f => f.position[0] == x && f.position[1] == y).TakeLembas();
        Tiles[x, y].TakeLembas(); 
    }

    public void SetPlayer(PlayerState player, int[] position)
    {
        Tiles[position[0], position[1]].Player = player;
    }
    public void RemovePlayer(int[] position)
    { 
        Tiles[position[0], position[1]].Player = null;
    }
      
    public bool HasPlayer(int[] pos)
    {
        return Tiles[pos[0], pos[1]].HasPlayer();
        // return Tiles([pos[0], pos[1]).P != null;
    }
    
    public void MovePlayer(int[] currentPosition, int[] newPosition)
    {
        var player = Tiles[currentPosition[0], currentPosition[1]].Player;
        Tiles[newPosition[0], newPosition[1]].SetPlayer(player);
        Tiles[currentPosition[0], currentPosition[1]].SetPlayer(null);
    }
    public bool HasWall(int[] tile1, int[] tile2)
    {
        // Console.Write("\nDEBUG: WALL BETWEEN[" + tile1[0] + "," + tile1[1] + "] and [" + tile2[0] + "," + tile2[1] + "]: ");
        Wall wall1 = new Wall(tile1, tile2);
        Wall wall2 = new Wall(tile2, tile1);
        // Console.Write((AllWalls.Contains(wall1) || AllWalls.Contains(wall2)));
        return (AllWalls.Contains(wall1) || AllWalls.Contains(wall2));
    }

    public Tile Field(int[] field)
    {
       // Console.WriteLine("DEBUG CHECKING FIELD [" + field[0] + "," + field[1] + "]"); 
        return Tiles[field[0], field[1]];
    }


    public void updateGameboard(string boardstateJsonString)
    {
        JObject boardstate = JObject.Parse(boardstateJsonString);
        try
        {
            JArray lembasFields = (JArray)boardstate.GetValue("lembasFields");
            foreach (JObject field in lembasFields)
            {
                int[] position = field.GetValue("position").ToObject<int[]>();
                int amount = field.GetValue("amount").ToObject<int>();
                Tiles[position[0], position[1]].SetLembas(amount);
            }
        }
        catch (System.NullReferenceException)
        {
        }
    }

//generates verticalWalls[,] and horizontalWalls[,] from Walls[, ,] 
    private void generateWallArrays()
    {
        VerticalWalls = new bool[Width , Height];
        HorizontalWalls = new bool[Width, Height];

        for (int i = 0; i < Walls.GetLength(0); i++)
        {
            if (Walls[i, 0, 0] != Walls[i, 1, 0])
            {
                VerticalWalls[Math.Min(Walls[i, 0, 0], Walls[i, 1, 0]), Walls[i, 0, 1]] = true;
            }
            else
            {
                HorizontalWalls[Walls[i, 0, 0], Math.Min(Walls[i, 0, 1], Walls[i, 1, 1])] = true;
            }
        }
        // Console.WriteLine("HORIZONTAL WALLS:");
        // for (int i = 0; i < Height; i++)
        // {
            // for (int j = 0; j < Width; j++)
            // {
                // if (HorizontalWalls[j, i])
                // {
                  // Console.Write("[" + j + "," + i + "]");  
                // }
            // } 
        // }
        // Console.WriteLine("VERTICAL WALLS:");
        // for (int i = 0; i < Height; i++)
        // {
            // for (int j = 0; j < Width; j++)
            // {
                // if (VerticalWalls[j, i])
                // {
                  // Console.Write("[" + j + "," + i + "]");  
                // }
            // } 
        // }
    }

    public List<Vector2> GetPositions(List<Vector2> boardConfig)
    {
        List<Vector2> positions = new List<Vector2>();
        foreach (Vector2 position in boardConfig)
        {
            // TODO: Suchlogik implementieren
            positions.Add(position);
        }
        return positions;
    }

}
