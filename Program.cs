using System;
using System.Collections.Generic;
using System.Threading.Tasks;

internal class Program
{
    const int MAP_WIDTH = 15;
    const int MAP_HEIGHT = 5;

    public static async Task<int> Main(string[] args)
    {
        // Create map N x N
        Map map = new Map(width: MAP_WIDTH, height: MAP_HEIGHT);

        Backtracking backtracker = new Backtracking();
        Kruskal kruskal = new Kruskal();
        Prim prim = new Prim();

        Random random = new Random();

        int seed = random.Next(int.MaxValue);

        List<Step> path1 = prim.GenerateMaze(map, seed);

        // Create renderer with map
        Renderer mapRenderer1 = new Renderer(map, path1);

        mapRenderer1.Start();

        while (true)
        {
            await mapRenderer1.Update();
        }
    }
}