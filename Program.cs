using System;

internal class Program
{
    const int MAP_WIDTH = 15;
    const int MAP_HEIGHT = 5;

    public static int Main(string[] args)
    {
        // 1. Создаем пустую карту размером N x N
        Map map = new Map(width: MAP_WIDTH, height: MAP_HEIGHT);

        // 3. Создаем объект бэктрекер и с помощью него обновляем
        Backtracker backtracker = new Backtracker();
        Random random = new Random();
        int seed = random.Next(int.MaxValue);
        backtracker.UpdateMapGeneratingMaze(map, seed);

        // 2. Отображаем карту
        Renderer renderer = new Renderer(map);
        renderer.Update();
        
        return 0;
    }
}