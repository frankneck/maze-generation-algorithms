public struct Step
{
    public Cell Current { get; private set; }
    public Cell Next { get; private set; }

    public Step(Cell current, Cell next)
    {
        Current = current;
        Next = next;
    }
}