using System.Collections.Generic;

public interface MazeGenerator
{
    public List<Step> GenerateMaze(Map map, int seed);
}