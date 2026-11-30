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

    public CellSkill RevealCell()
    {
        State = CellState.Revealed;

        if (Skill == CellSkill.None) return CellSkill.None;

        switch (Skill)
        {
            case CellSkill.Shield:
                Console.WriteLine("Obtained: Shield");
                return CellSkill.Shield;

            case CellSkill.DestroyTile:
                Console.WriteLine("Obtained: Tile Destroyer");
                return CellSkill.DestroyTile;

            case CellSkill.RevealRandomMines:
                Console.WriteLine("Obtained: Detector");
                return CellSkill.RevealRandomMines;

            default:
                return CellSkill.None;;
        }
        
    }
}
