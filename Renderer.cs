using System;
using System.Collections.Generic;
using System.Threading.Tasks;

internal sealed class Renderer
{
    private const char WALL_CHAR = '#';
    private const char SPACE_CHAR = '/';
    private const int DELAY_MS = 100;

    private Map _currentMap;
    private List<Step> _stepPath;

    private char[,] _mapRenderer;
    private int _mapRendererWidth => _currentMap.Width * 2 + 1; 
    private int _mapRendererHeight => _currentMap.Height * 2 + 1;

    public Renderer(Map map, List<Step> path)
    {
        _currentMap = map;
        _stepPath = path;

        _mapRenderer = new char[_mapRendererHeight, _mapRendererWidth];
    }

    public void UpdateMap(Map map, List<Step> path)
    {
        _currentMap = map;
        _stepPath = path;

        _mapRenderer = new char[_mapRendererHeight, _mapRendererWidth];
    }

    public void Start()
    {
        for (int y = 0; y < _mapRendererHeight; y++)
        {
            for (int x = 0; x < _mapRendererWidth; x++)
            {
                _mapRenderer[y, x] = WALL_CHAR;
            }
        }
    }

    public async Task Update()
    {
        await UpdateMapRenderer();
    }

    private async Task RenderMap()
    {
        Console.Clear();

        for (int y = 0; y < _mapRendererHeight; y++)
        {
            for (int x = 0; x < _mapRendererWidth; x++)
            {
                Console.Write(_mapRenderer[y, x]);
            }
            Console.WriteLine();
        }

        await Task.Delay(DELAY_MS);
    }

    private async Task UpdateMapRenderer()
    { 
        RenderCell(_currentMap[0, 0]);

        await Task.Delay(10);

        for (int i = 0; i < _stepPath.Count; i++)
        {
            Cell current = _stepPath[i].Current;
            Cell next = _stepPath[i].Next;

            RenderPassage(current, next);

            await RenderMap(); 
        }
    }

    private void RenderPassage(Cell current, Cell next)
    {
        int currentX = 2 * current.x + 1;
        int currentY = 2 * (_currentMap.Height - 1 - current.y) + 1;

        int nextX = 2 * next.x + 1;
        int nextY = 2 * (_currentMap.Height - 1 - next.y) + 1; 

        int passageX = (nextX + currentX) / 2;
        int passageY = (nextY + currentY) / 2;

        _mapRenderer[passageY, passageX] = SPACE_CHAR;

        RenderCell(next);
    }

    private void RenderCell(Cell cell)
    {
        int currentX = 2 * cell.x + 1;
        int currentY = 2 * (_currentMap.Height - 1 - cell.y) + 1;

        _mapRenderer[currentY, currentX] = SPACE_CHAR;
    }
}