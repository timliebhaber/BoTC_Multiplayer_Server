using BotC_Server.Handlers.Pathfinding;
namespace BotC_Server.Tests;

using Xunit;

public class Pathfinding2DTests
{
    
    public Pathfinding2DTests() {}

    [Fact]
    public void TestValidGameboard()
    {
        // Arrange
        bool[,] testObstacleBoard = new bool[5, 4] { 
            {true, false , true, true},
            {true, false, false, true}, 
            {true, true, false, true}, 
            {true, false, false, true},
            {true, false, true, true}
        };
        
        int[] startTile = new int[2]{0, 1};
        int[] endTile = new int[2]{4, 1};

        Grid2D testGrid = new Grid2D(testObstacleBoard, startTile, endTile);

        // Act
        Pathfinding2D testPathfinding = new Pathfinding2D(testGrid);

        List<Node2D> testPathList = testPathfinding.FindPath();

        int[,] path = new int[testPathList.Count, 2];
        int i = 0;
        testPathfinding.FindPath().ForEach(node2D =>
        {
            path[i, 0] = node2D.GridY;
            path[i, 1] = node2D.GridX;
            i++;
        });

        int[,] expectedPath = new int[6, 2] {{0, 1}, {1, 1}, {1, 2} , {2, 2}, {3, 2}, {3, 1}};
        
        // Test
        Assert.Equal(expectedPath, path);
    }

    [Fact]
    public void TestInvalidGameboard()
    {
        // Arrange
        bool[,] testObstacleBoard = new bool[5, 4] { 
            {true, false , true, true},
            {true, false, false, true}, 
            {true, true, false, true}, 
            {true, true, false, true},
            {true, false, true, true}
        };
        
        int[] startTile = new int[2]{0, 1};
        int[] endTile = new int[2]{4, 1};

        Grid2D testGrid = new Grid2D(testObstacleBoard, startTile, endTile);

        // Act
        Pathfinding2D testPathfinding = new Pathfinding2D(testGrid);
        
        
        // Test
        Assert.Empty(testPathfinding.FindPath());
    }
    
    [Fact]
    public void TestEyeOfSauronDistance()
        {
            // Arrange
            bool[,] testObstacleBoard = new bool[3, 3] ;
            
            int[] startTile = new int[2]{1, 0};
            int[] endTile = new int[2]{1, 1};
    
            Grid2D testGrid = new Grid2D(testObstacleBoard, startTile, endTile);
    
            // Act
            Pathfinding2D testPathfinding = new Pathfinding2D(testGrid);

            int expectedDistance = 1; 
            // Test
            Assert.Equal(expectedDistance, testPathfinding.FindPath().Count);
        }
}