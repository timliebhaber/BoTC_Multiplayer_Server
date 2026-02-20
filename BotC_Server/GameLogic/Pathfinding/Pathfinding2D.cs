namespace BotC_Server.Handlers.Pathfinding;

public class Pathfinding2D
{
    public Pathfinding2D(Grid2D grid2D)
    {
        this.Grid = grid2D;
    }

    private Grid2D Grid { get; }

    private List<Node2D> openList;
    private List<Node2D> closedList;
    
    public List<Node2D> FindPath()
    {
        
        var start = Grid.Grid[Grid.StartTile[0], Grid.StartTile[1]];
        var end = Grid.Grid[Grid.EndTile[0], Grid.EndTile[1]];

        //TODO: Implement a shortest-path-pathfinding algorithmus (A-Star recommended) to find the shortest path between the start and the endNode
        //TODO: Note: the "Node2D" class is prepared for the A-Star algorithm, you may need to modify them for any other algorithm
        //  Initialize gCost of every Node with MaxValue
        foreach (Node2D node in Grid.Grid)
        {
            node.gCost = int.MaxValue;
        }
        start.gCost = 0;
        start.hCost = Heuristic(start, end);
        
        openList = new List<Node2D>{start};
        closedList = new List<Node2D>();

        while (openList.Count > 0)
        {
            var currentNode = GetLowestFCostNode2D(openList);
            //  Reached end node
            if (currentNode == end)
            {
                return GetPath(end);
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode);
            foreach (Node2D neighbor in Grid.GetNeighbors(currentNode))
            {
                if (closedList.Contains(neighbor)) continue;

                var testGCost = currentNode.gCost + 1;
                if (testGCost < neighbor.gCost)
                {
                    neighbor.gCost = testGCost;
                    neighbor.hCost = Heuristic(neighbor, end);
                    neighbor.parent = currentNode;

                    if (!openList.Contains(neighbor))
                    {
                        openList.Add(neighbor);
                    }
                }
            }
        }
        //Searched whole map -> no path possible
        List<Node2D> emptyPath = new List<Node2D>() { };
        return emptyPath;
    }

    private int Heuristic(Node2D current, Node2D destination)
    {
        //Get distance and consider negative integers even though not possbile in Grid2D
        var xDistance = Math.Abs(current.GridX - destination.GridX);
        var yDistance = Math.Abs(current.GridY - destination.GridY);

        return xDistance + yDistance;
    }

    private Node2D GetLowestFCostNode2D(List<Node2D> nodeList)
    {
        Node2D lowest = nodeList[0];
        for (var i = 1; i < nodeList.Count; i++)
        {
            if (nodeList[i].FCost < lowest.FCost)
            {
                lowest = nodeList[i];
            }
        }

        return lowest;
    }

    private List<Node2D> GetPath(Node2D end)
    {
        List<Node2D> path = new List<Node2D>();
        var current = end;
        while (current.parent != null)
        {
            current = current.parent;
            path.Add(current);
        }
        path.Reverse();
        return path;
    }
    
    public void SetObstacle(bool isObstacle, int x, int y)
    {
        Grid.Grid[x,y].SetObstacle(isObstacle);
    }
}