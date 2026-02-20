namespace BotC_Server.Handlers.Pathfinding;

public class Grid2D
{
    public Node2D[,] Grid;
    
    private int _gridSizeX;
    private int _gridSizeY;


    public int[] StartTile { get; }// [y, x]

    public int[] EndTile { get; }

    public Grid2D(bool[,] obstacleBoard, int[] startTile, int[] endTile)
    {
        StartTile = startTile;
        EndTile = endTile;
        _gridSizeX = obstacleBoard.GetLength(1);
        _gridSizeY = obstacleBoard.GetLength(0);// y also bool[y,0]
        Grid = CreateGrid(obstacleBoard, _gridSizeX, _gridSizeY);
    }


    private Node2D[,] CreateGrid(bool[,] obstacleBoard, int gridSizeX, int gridSizeY)
    {
        var grid = new Node2D[gridSizeY, gridSizeX];

        for (var y = 0; y < gridSizeY; y++)
        {
            for (var x = 0; x < gridSizeX; x++)
            {
                grid[y, x] = new Node2D(obstacleBoard[y, x], x, y);
            }
        }

        return grid;
    }

    
    public List<Node2D> GetNeighbors(Node2D node)
    {
        var neighbors = new List<Node2D>();

        //TODO: get the neighboring squares, Hint: all nodes are stored in the "Grid" variable 
        if (node.GridX - 1 >= 0 && !Grid[node.GridY, node.GridX - 1].obstacle)
        {
            //  Left node
            neighbors.Add(Grid[node.GridY, node.GridX - 1]);
        }
        if (node.GridX + 1 < _gridSizeX && !Grid[node.GridY, node.GridX + 1].obstacle)
        {
            //  Right node
            neighbors.Add(Grid[node.GridY, node.GridX + 1]);
        }
        if (node.GridY - 1 >= 0 && !Grid[node.GridY - 1, node.GridX].obstacle)
        {
            //  Bottom node
            neighbors.Add(Grid[node.GridY - 1, node.GridX]);
        }
        if (node.GridY + 1 < _gridSizeY && !Grid[node.GridY + 1, node.GridX].obstacle)
        {
            //  Top node
            neighbors.Add(Grid[node.GridY + 1, node.GridX]);
        }
        return neighbors;
    }
}