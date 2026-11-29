namespace MarkAndSweep;

public enum CellState
{
    Hidden,
    Revealed,
    Flagged
}

public enum CellSkill
{
    None,
    Shield,
    DestroyTile,
    RevealRandomMines
}

// The smallest membrane-bound structural and functional unit of all known living organisms.
public sealed class Cell
{
    public bool IsMine { get; set; }
    public CellState State { get; set; } = CellState.Hidden;
    public CellSkill Skill { get; set; } = CellSkill.None;
    public int AdjacentMines { get; set; }
    public bool Exploded { get; set; }
    public bool IsUnknownTile { get; set; }
}
