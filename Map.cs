using System;
using System.Collections.Generic;

public class Map
{
    // Accessed info about _cells
    public int Height => _cells.GetLength(0);
    public int Width => _cells.GetLength(1);
    public int Length => _cells.Length;

    // We can point to Cell via X and Y (from left low corner)
    public Cell this[int x, int y] => _cells[Height - 1 - y, x];

    private Cell[,] _cells;

    private Direction[] directions =
    {
        new Direction(-1, 0),
        new Direction(1, 0),
        new Direction(0, 1),
        new Direction(0, -1),
    };

    /// Create Map with values starting from left low corner
    public Map(int width, int height)
    {
        _cells = new Cell[height, width];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _cells[y, x] = new Cell(x, Height - y - 1);
            }
        }
    }

    public void Draw()
    {
        for (int y = Height - 1; y >= 0; y--)
        {
            for (int x = 0; x < Width; x++)
            {
                var cell = this[x, y];
                Console.Write($"[X:{cell.x}; Y:{cell.y}] ");
            }

            Console.WriteLine();
        }
    }

    public IEnumerable<Cell> GetNeighbors(Cell cell)
    {
        for (int i = 0; i < directions.Length; i++)
        {
            int x = cell.x + directions[i].x; 
            int y = cell.y + directions[i].y;

            // If x and y is positive and they aren't greater than max values of array
            if (x >= 0 && y >= 0 && x < Width && y < Height)
            {
                yield return this[x, y]; 
            }
        }
    }
}

public struct Direction
{
    public int x { get; }
    public int y { get; }

    public Direction(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}