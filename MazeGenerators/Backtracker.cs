using System;
using System.Collections.Generic;
using System.Linq;


// This object update map generating maze via Backtracking
public class Backtracking : MazeGenerator
{
    private readonly Stack<Cell> _stack = new Stack<Cell>();
    private readonly Dictionary<Cell, bool> _visited = new Dictionary<Cell, bool>();

    private Cell _currentCell = new Cell();
    private List<Step> _path = new List<Step>();

    /// <summary>
    /// Updates current map generating maze via seed
    /// </summary>
    public List<Step> GenerateMaze(Map map, int seed)
    {
        if (map.Length <= 0)
            throw new Exception("Map doesn't have elements"); 

        Random random = new Random(seed);

        // 1. Start with origin of map
        _currentCell = map[0, 0];
        _visited.Add(_currentCell, true);
        _stack.Push(_currentCell);

        // 2. Pass through all map vertices
        while (_visited.Count < map.Length)
        {
            // 2.1. Find all neighbors of current cell 
            IEnumerable<Cell> neighbors = map.GetNeighbors(_currentCell);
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
                _currentCell = _stack.First();
            }
            else
            {
                int randomIndex = random.Next(0, unvisitedNeighbors.Count);
                Cell nextCell = unvisitedNeighbors[randomIndex];
                
                Step step = new Step(_currentCell, nextCell);

                _stack.Push(nextCell);
                _visited.Add(nextCell, true);
                _path.Add(step);

                Helper.ChangeWallState(step);

                _currentCell = nextCell;
            }
        }

        return _path;
    }
}