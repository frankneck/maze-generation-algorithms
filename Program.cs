using System;
using System.Collections.Generic;
using System.Threading.Tasks;

internal class Program
{
    const int MAP_WIDTH = 7;
    const int MAP_HEIGHT = 4;

    public static async Task<int> Main(string[] args)
    {
        // Create map N x N
        Map map = new Map(width: MAP_WIDTH, height: MAP_HEIGHT);

        // Create backtracker object
        Backtracker backtracker = new Backtracker();
        Prim prim = new Prim();

        Random random = new Random();

        int seed = random.Next(int.MaxValue);
        List<Step> path = prim.GenerateMaze(map, seed);

        // Create renderer with map
        Renderer renderer = new Renderer(map, path);

        renderer.Start();

        while (true)
        {
            await renderer.Update();
        }
    }
}