using System;

public class Cell
{
    public int x { get; }
    public int y { get; }

    public WallState WallState = WallState.Up | WallState.Right | WallState.Left | WallState.Down;

    public Cell(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}

[Flags]
public enum WallState : byte
{
    None = 0,
    Left = 1 << 0, // 0001
    Up = 1 << 1, // 0010
    Right = 1 << 2, // 0100
    Down = 1 << 3 // 1000
}