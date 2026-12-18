using System;
using System.Collections.Generic;
using System.Linq;

public class Kruskal : MazeGenerator
{
    private readonly List<Step> _predictedSteps = new List<Step>();
    private readonly Dictionary<Cell, Cell> _parents = new Dictionary<Cell, Cell>();
    private readonly List<Step> _path = new List<Step>();

    public List<Step> GenerateMaze(Map map, int seed)
    {
        Random random = new Random(seed);

        FindPredictedSteps(map); 

        while (_predictedSteps.Count > 0)
        {
            int index = random.Next(0, _predictedSteps.Count);
            Step step = _predictedSteps[index];
            _predictedSteps.RemoveAt(index);

            if (Find(step.Current) != Find(step.Next))
            {
                Union(step.Current, step.Next);
                Helper.ChangeWallState(step);
                _path.Add(step);
            }
        }

        return _path;
    }

    private Cell Find(Cell cell)
    {
        if (_parents[cell] != cell)
            _parents[cell] = Find(_parents[cell]);

        return _parents[cell];
    }

    private void Union(Cell a, Cell b)
    {
        Cell rootA = Find(a);
        Cell rootB = Find(b);

        if (rootA == rootB)
            return;

        _parents[rootA] = rootB;
    }

    private void FindPredictedSteps(Map map)
    {
        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                Cell c = map[x, y];
                var neighbors = map.GetNeighbors(c);

                // Add this cell to this cell as parent (it points itself)
                // (0, 0) -> (0, 0), (1, 0) -> (1, 0) и т.д.
                _parents.Add(c, c);

                foreach (var n in neighbors)
                {
                    if (n.x > c.x || n.y > c.y)
                        _predictedSteps.Add(new Step(c, n));
                }
            }
        }
    }
}
