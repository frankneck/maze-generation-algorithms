using System;

internal sealed class Renderer
{
    private char _wallChar = '#';
    private char _verticeChar = ' ';
    private Map _currentMap;

    private char[,] _mapRenderer;
    private int _mapRendererWidth => _currentMap.Width * 2 + 1; 
    private int _mapRendererHeight => _currentMap.Height * 2 + 1;

    public Renderer(Map map)
    {
        _currentMap = map;
        _mapRenderer = new char[_mapRendererHeight, _mapRendererWidth];
    }

    public void UpdateMap(Map map)
    {
        _currentMap = map;
        _mapRenderer = new char[_mapRendererHeight, _mapRendererWidth];
    }

    public void Update()
    {
        UpdateMapRenderer();
        RenderMap(); 
    }

    private void RenderMap()
    {
        for (int y = 0; y < _mapRenderer.GetLength(0); y++)
        {
            for (int x = 0; x < _mapRenderer.GetLength(1); x++)
            {
                Console.Write(_mapRenderer[y, x]);
            }
            
            Console.WriteLine();
        }
    }

    private void UpdateMapRenderer()
    {
        for (int y = 0; y < _mapRendererHeight; y++)
        {
            for (int x = 0; x < _mapRendererWidth; x++)
            {
                _mapRenderer[y, x] = _wallChar;
            }
        }

        for (int y = _currentMap.Height - 1; y >= 0; y--)
        {
            for (int x = 0; x < _currentMap.Width; x++)
            {
                Cell cell = _currentMap[x, y];

                int renderY = 2 * (_currentMap.Height - 1 - cell.y) + 1;
                int renderX = 2 * cell.x + 1;

                // Сама клетка
                _mapRenderer[renderY, renderX] = _verticeChar;

                // Up
                if ((cell.WallState & WallState.Up) == 0)
                {
                    _mapRenderer[renderY - 1, renderX] = _verticeChar;
                }

                // Down
                if ((cell.WallState & WallState.Down) == 0)
                {
                    _mapRenderer[renderY + 1, renderX] = _verticeChar;
                }

                // Left
                if ((cell.WallState & WallState.Left) == 0)
                {
                    _mapRenderer[renderY, renderX - 1] = _verticeChar;
                }

                // Right
                if ((cell.WallState & WallState.Right) == 0)
                {
                    _mapRenderer[renderY, renderX + 1] = _verticeChar;
                }
            }
        }
    }
}