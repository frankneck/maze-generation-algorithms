public static class Helper
{
    public static void ChangeWallState(Step step)
    {
        Cell a = step.Current;
        Cell b = step.Next;

        int dx = b.x - a.x;
        int dy = b.y - a.y;

        switch (dx, dy)
        {
            // left
            case (-1, 0):
                a.WallState &= ~WallState.Left;
                b.WallState &= ~WallState.Right;
                break;

            // up
            case (0, 1):
                a.WallState &= ~WallState.Up;
                b.WallState &= ~WallState.Down;
                break;

            // right
            case (1, 0):
                a.WallState &= ~WallState.Right;
                b.WallState &= ~WallState.Left;
                break;

            // down
            case (0, -1):
                a.WallState &= ~WallState.Down;
                b.WallState &= ~WallState.Up;
                break;
        }
    }
}