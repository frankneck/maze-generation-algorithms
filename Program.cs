using System;
using System.Collections.Generic;
using System.Threading.Tasks;

internal class Program
{
    const int MAP_WIDTH = 15;
    const int MAP_HEIGHT = 5;

    public static async Task<int> Main(string[] args)
    {
        // 1. Создаем пустую карту размером N x N
        Map map = new Map(width: MAP_WIDTH, height: MAP_HEIGHT);

        // 3. Создаем объект бэктрекер и с помощью него обновляем
        Backtracker backtracker = new Backtracker();
        Random random = new Random();

        int seed = random.Next(int.MaxValue);
        var stepPath = backtracker.UpdateMapGeneratingMaze(map, seed);

        // 2. Отображаем карту
        Renderer renderer = new Renderer(map, stepPath);

        renderer.Start();

        while (true)
        {
            await renderer.Update();
        }
    }
}