using System;
using System.Collections.Generic;
using System.Linq;


// This object update map generating maze via Backtracking
public class Backtracker
{
    private static Cell _current;
    private readonly List<Step> _stepPath = new List<Step>();
    private readonly Stack<Cell> _stack = new Stack<Cell>();
    private readonly Dictionary<Cell, bool> _visited = new Dictionary<Cell, bool>();

    /// <summary>
    /// Updates current map generating maze via seed
    /// </summary>
    public List<Step> UpdateMapGeneratingMaze(Map map, int seed)
    {
        if (map.Length <= 0)
            throw new Exception("Map doesn't have elements"); 

        Random random = new Random(seed);

        // 1. Start with origin of map
        _current = map[0, 0];
        _visited.Add(_current, true);
        _stack.Push(_current);

        // 2. Pass through all map vertices
        while (_visited.Count < map.Length)
        {
            // 2.1. Find all neighbors of current cell 
            IEnumerable<Cell> neighbors = map.GetNeighbors(_current);
            List<Cell> unvisitedNeighbors = new List<Cell>();

            // 2.2. Check that neighbor aren't visited
            foreach (var neighbor in neighbors)
            {
                if (_visited.ContainsKey(neighbor))
                    continue;

                unvisitedNeighbors.Add(neighbor); 
            }

            // If we don't have unvisited neighbours we just remove from stack and try again 
            if (unvisitedNeighbors.Count <= 0)
            {
                _stack.Pop();
                _current = _stack.First();
            }
            else
            {
                int randomIndex = random.Next(0, unvisitedNeighbors.Count);
                Cell nextCell = unvisitedNeighbors[randomIndex];
                
                _stack.Push(nextCell);
                _visited.Add(nextCell, true);
                _stepPath.Add(new Step(_current, nextCell));

                ChangeWallState(_current, nextCell);

                _current = nextCell;
            }
        }

        return _stepPath;
    }

    private void ChangeWallState(Cell currentCell, Cell nextCell)
    {
        int dx = nextCell.x - currentCell.x;
        int dy = nextCell.y - currentCell.y;

        switch (dx, dy)
        {
            // left
            case (-1, 0):
                currentCell.WallState &= ~WallState.Left;
                nextCell.WallState &= ~WallState.Right;
                break;
            // up
            case (0, 1):
                currentCell.WallState &= ~WallState.Up;
                nextCell.WallState &= ~WallState.Down;
                break;
            // right
            case (1, 0):
                currentCell.WallState &= ~WallState.Right;
                nextCell.WallState &= ~WallState.Left;
                break;
            // down
            case (0, -1):
                currentCell.WallState &= ~WallState.Down;
                nextCell.WallState &= ~WallState.Up;
                break;
        }
    }
}