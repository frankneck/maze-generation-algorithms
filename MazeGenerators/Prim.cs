using System;
using System.Collections.Generic;

public class Prim : MazeGenerator
{
    private List<Step> _frontier =  new List<Step>(); 
    private Dictionary<Cell, bool> _visited =  new Dictionary<Cell, bool>();

    private List<Step> _path = new List<Step>();

    public List<Step> GenerateMaze(Map map, int seed)
    {
        Random random = new Random(seed);

        Cell first = map[0, 0];
        var neighbors = map.GetNeighbors(first);

        foreach (var n in neighbors)
        {
            Step step = new Step(first, n);
            _frontier.Add(step);
        }

        _visited.Add(first, true); 

        while (_frontier.Count > 0)
        {
            int i = random.Next(0, _frontier.Count);
            Step currentStep = _frontier[i];
            _frontier.RemoveAt(i);

            if (_visited.ContainsKey(currentStep.Next))
                continue;

            _path.Add(currentStep);

            Helper.ChangeWallState(currentStep); 

            _visited.Add(currentStep.Next, true);

            neighbors = map.GetNeighbors(currentStep.Next);

            foreach (var n in neighbors)
            {
                if (!_visited.ContainsKey(n))
                {
                    Step newStep = new Step(currentStep.Next, n);
                    _frontier.Add(newStep);
                }
            }
        }

        return _path;
    }
}