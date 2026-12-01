using Raylib_cs;

namespace MarkAndSweep;

public enum GameStatus
{
    Ready,    // board created, no click yet (mines not placed)
    Playing,
    Won,
    Lost
}

/// <summary>Pure game logic: no rendering or input in here.</summary>
public sealed class Board
{
    
    private SoundPriority _pendingSound = SoundPriority.None;
    public enum SoundPriority
    {
        None = 0,
        RevealCell = 1,
        FlagPlace = 2,
        FlagRemove = 3,
        FloodReveal = 4,
        MineExplode = 10,
        Win = 11,
        SkillTileAppear = 5,
        SkillTileGet = 6,
        SkillTileShield = 7
    }

    private readonly Random _rng;
    private Sound sound;
    private int _revealedSafeCells;

    public int Columns { get; }
    public int Rows { get; }
    public int MineCount { get; set; }
    public Cell[,] Cells { get; }
    public GameStatus Status { get; private set; } = GameStatus.Ready;
    public int FlagsPlaced { get; private set; }
    public int MinesRemaining => MineCount - FlagsPlaced;

    
    // SKILL TILES
    public bool SkillTilesCanBeSpawned = false;

    private int _skillShieldCount;
    public int MaxShieldCount = 1;
    public int SkillShieldCount
    {
        get => _skillShieldCount;
        set => _skillShieldCount = Math.Clamp(value, 0, MaxShieldCount);
    }

    public Board(Difficulty difficulty, Random? rng = null)
    {
        Columns = difficulty.Columns;
        Rows = difficulty.Rows;
        MineCount = Math.Min(difficulty.Mines, Columns * Rows - 1);
        _rng = rng ?? new Random();

        Cells = new Cell[Columns, Rows];
        for (int x = 0; x < Columns; x++)
            for (int y = 0; y < Rows; y++)
                Cells[x, y] = new Cell();
    }

    public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Columns && y < Rows;

    // ---------------------------------------------------------------- actions

    private void RequestSound(SoundPriority priority)
    {
        if (priority > _pendingSound)
            _pendingSound = priority;
    }

    private void PlayPendingSound()
    {
        switch (_pendingSound)
        {
            case SoundPriority.RevealCell:
                PlaySound(SoundPriority.RevealCell);
                break;

            case SoundPriority.FlagPlace:
                PlaySound(SoundPriority.FlagPlace);
                break;

            case SoundPriority.FlagRemove:
                PlaySound(SoundPriority.FlagRemove);
                break;

            case SoundPriority.FloodReveal:
                PlaySound(SoundPriority.FloodReveal);
                break;

            case SoundPriority.MineExplode:
                PlaySound(SoundPriority.MineExplode);
                break;

            case SoundPriority.Win:
                PlaySound(SoundPriority.Win);
                break;

            case SoundPriority.SkillTileAppear:
                PlaySound(SoundPriority.SkillTileAppear);
                break;

            case SoundPriority.SkillTileGet:
                PlaySound(SoundPriority.SkillTileGet);
                break;

            case SoundPriority.SkillTileShield:
                PlaySound(SoundPriority.SkillTileShield);
                break;
        }

        _pendingSound = SoundPriority.None;
    }

    private void PlaySound(SoundPriority sfx)
    {
        if (Raylib.IsSoundPlaying(sound))
        {
            Raylib.StopSound(sound);
        }

        sound = sfx switch
        {
            SoundPriority.RevealCell => Theme.cellReveal,
            SoundPriority.FlagPlace => Theme.flagPlace,
            SoundPriority.FlagRemove => Theme.flagRemove,
            SoundPriority.FloodReveal => Theme.floodReveal,
            SoundPriority.MineExplode => Theme.mineExplode,
            SoundPriority.Win => Theme.win,
            SoundPriority.SkillTileAppear => Theme.skillTileAppear,
            SoundPriority.SkillTileGet => Theme.skillTileGet,
            SoundPriority.SkillTileShield => Theme.skillTileShield,
            SoundPriority.None => Theme.cellReveal,
            _ => Theme.cellReveal
        };

        Raylib.PlaySound(sound);
    }

    /// <summary>Reveal a hidden cell. The very first reveal is always safe.</summary>
    public void Reveal(int x, int y)
    {
        if (!InBounds(x, y) || Status is GameStatus.Won or GameStatus.Lost) return;
        if (Cells[x, y].State != CellState.Hidden) return;   

        if (Status == GameStatus.Ready)
        {
            PlaceMines(x, y);
            Status = GameStatus.Playing;
        }

        RevealCell(x, y);
        CheckWin();

        InsertSkillTile(x, y);
        SkillTilesCanBeSpawned = true;
        UpdateAdjacentMineCount();
        PlayPendingSound();
    }

    /// <summary>Toggle a flag on a hidden cell.</summary>
    public void ToggleFlag(int x, int y)
    {
        if (!InBounds(x, y) || Status is GameStatus.Won or GameStatus.Lost) return;

        Cell cell = Cells[x, y];
        switch (cell.State)
        {
            case CellState.Hidden:
                cell.State = CellState.Flagged;
                PlaySound(SoundPriority.FlagPlace);

                // Moves the current housed skill of the cell to a random adjacent cell
                if (cell.Skill != CellSkill.None) 
                {
                    CellSkill currentSkill = cell.Skill;
                    cell.Skill = CellSkill.None;
                    
                    var availableNeighbors = new List<(int X, int Y)>();
                    foreach (var (nx, ny) in Neighbors(x, y))
                    {
                        if (Cells[nx, ny].State == CellState.Hidden && Cells[nx, ny].Skill == CellSkill.None)
                        {
                            availableNeighbors.Add((nx, ny));
                        }     
                    }
                    
                    if (availableNeighbors.Count > 0)
                    {
                        int targetCell = (int) _rng.NextInt64(0, availableNeighbors.Count);
                        Cells[availableNeighbors[targetCell].X, availableNeighbors[targetCell].Y].Skill = currentSkill;
                    }
                }

                FlagsPlaced++;
                break;
            case CellState.Flagged:
                cell.State = CellState.Hidden;
                PlaySound(SoundPriority.FlagRemove);
                FlagsPlaced--;
                break;
        }
    }

    /// <summary>
    /// "Chording": on a revealed number whose adjacent flag count matches the number,
    /// reveal every remaining hidden neighbour at once.
    /// </summary>
    public void Chord(int x, int y)
    {
        if (!InBounds(x, y) || Status != GameStatus.Playing) return;

        Cell cell = Cells[x, y];
        if (cell.State != CellState.Revealed || cell.AdjacentMines == 0) return;

        int flags = 0;
        foreach (var (nx, ny) in Neighbors(x, y))
            if (Cells[nx, ny].State == CellState.Flagged) flags++;

        if (flags != cell.AdjacentMines) return;

        bool isChordSuccessful = false;
        foreach (var (nx, ny) in Neighbors(x, y))
        {
            if (Cells[nx, ny].State == CellState.Hidden)
            {
                RevealCell(nx, ny);
                isChordSuccessful = true;
            }
        }

        CheckWin();

        if (isChordSuccessful)
        {
            InsertSkillTile(x, y);
            SkillTilesCanBeSpawned = true;
            UpdateAdjacentMineCount();
            PlayPendingSound();
        }
    }

    // --------------------------------------------------------------- internals

    private void RevealCell(int x, int y)
    {
        if (Status != GameStatus.Playing) return;

        Cell cell = Cells[x, y];
        if (cell.State != CellState.Hidden) return;

        if (cell.IsMine)
        {
            if (SkillShieldCount > 0) // SHIELD FUNCTIONALITY
            {
                RequestSound(SoundPriority.SkillTileShield);
                SkillShieldCount--;
                MineCount--;
                cell.IsMine = false;
                
            } else
            {
                cell.Exploded = true;
                RequestSound(SoundPriority.MineExplode);
                Status = GameStatus.Lost;
                Console.WriteLine("BOOOOM! YOU LOST!");
                return;
            }
        }

        FloodReveal(x, y, cell);
    }

    /// <summary>Iterative flood fill (no recursion, so Expert boards can't overflow the stack).</summary>
    private void FloodReveal(int startX, int startY, Cell c)
    {
        var stack = new Stack<(int X, int Y)>();
        stack.Push((startX, startY));

        int floodSoundThreshold = 0;
        bool skillCollected = false;

        while (stack.Count > 0)
        {
            var (x, y) = stack.Pop();
            Cell cell = Cells[x, y];
            if (cell.State != CellState.Hidden || cell.IsMine) continue;

            CellSkill temp = cell.RevealCell(); // Returns the cell skill
            
            switch (temp)
            {
                case CellSkill.Shield:
                    SkillShieldCount++;
                    break;
                default:
                    break;
            }
            
            if (temp != CellSkill.None) skillCollected = true;
            if (cell.Skill != CellSkill.None) cell.Skill = CellSkill.None;

            _revealedSafeCells++;
            floodSoundThreshold++;

            if (cell.AdjacentMines != 0) continue;

            foreach (var (nx, ny) in Neighbors(x, y))
                if (Cells[nx, ny].State == CellState.Hidden)
                    stack.Push((nx, ny));

        }

        // Play the right sound
        if (skillCollected)
            RequestSound(SoundPriority.SkillTileGet);
        else if (floodSoundThreshold > 1)
            RequestSound(SoundPriority.FloodReveal);
        else
            RequestSound(SoundPriority.RevealCell);
    }

    private void CheckWin()
    {
        if (Status != GameStatus.Playing) return;
        if (_revealedSafeCells != Columns * Rows - MineCount) return;

        Status = GameStatus.Won;
        RequestSound(SoundPriority.Win);

        // Auto-flag all mines as the victory state.
        foreach (Cell cell in Cells)
        {
            if (cell.IsMine && cell.State != CellState.Flagged)
                cell.State = CellState.Flagged;
        }
        FlagsPlaced = MineCount;
    }

    private void PlaceMines(int safeX, int safeY)
    {
        // Keep the first click AND its neighbours mine-free (so it opens up),
        // unless the board is too crowded for that.
        bool protectNeighbourhood = Columns * Rows - 9 >= MineCount;

        var candidates = new List<int>(Columns * Rows);
        for (int y = 0; y < Rows; y++)
        {
            for (int x = 0; x < Columns; x++)
            {
                if (x == safeX && y == safeY) continue;
                if (protectNeighbourhood && Math.Abs(x - safeX) <= 1 && Math.Abs(y - safeY) <= 1) continue;
                candidates.Add(y * Columns + x);
            }
        }

        // Partial Fisher-Yates shuffle: pick MineCount distinct candidates.
        for (int i = 0; i < MineCount; i++)
        {
            int j = _rng.Next(i, candidates.Count);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);

            int index = candidates[i];
            Cells[index % Columns, index / Columns].IsMine = true;
        }

        // Partial Fisher-Yates shuffle: insert unknown tiles
        for (int i = 0; i < MineCount; i++)
        {
            int j = _rng.Next(i, candidates.Count);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
            
            int index = candidates[i];

            // Checks if candidate cell is already revealed and not a mine
            if (Cells[index % Columns, index / Columns].IsMine == true && Cells[index % Columns, index / Columns].State == CellState.Revealed) continue;
            Cells[index % Columns, index / Columns].IsUnknownTile = true;
        }

        UpdateAdjacentMineCount();
    }

    private void UpdateAdjacentMineCount()
    {
        for (int x = 0; x < Columns; x++)
        {
            for (int y = 0; y < Rows; y++)
            {
                int count = 0;
                foreach (var (nx, ny) in Neighbors(x, y))
                    if (Cells[nx, ny].IsMine) count++;
                Cells[x, y].AdjacentMines = count;
            }
        }
    }

    private IEnumerable<(int X, int Y)> Neighbors(int x, int y)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx, ny = y + dy;
                if (InBounds(nx, ny)) yield return (nx, ny);
            }
        }
    }

    public void InsertSkillTile(int startX, int startY)
    {
        int chance = (int) _rng.NextInt64(0, 100);
        if (Status != GameStatus.Playing) return;
        if (Status == GameStatus.Won || Status == GameStatus.Lost) return;
        if (!SkillTilesCanBeSpawned) return;
        if (chance <= 0) return;

        List<Cell> availableCells = new List<Cell>();
        int maxSkillTiles = 5;
        int currentSkillTiles = 0;
        
        int skillRng = (int) _rng.NextInt64(1, 4);
        CellSkill skill = skillRng switch
        {
            1 => CellSkill.Shield,
            2 => CellSkill.DestroyTile,
            3 => CellSkill.RevealRandomMines,
            _ => CellSkill.None
        };

        foreach (Cell cell in Cells)
        {
            if (Cells[startX, startY] == cell) continue;
            if (cell.State == CellState.Hidden && cell.Skill == CellSkill.None) availableCells.Add(cell);  
            if (cell.Skill != CellSkill.None) currentSkillTiles++;
        }
        
        if (currentSkillTiles <= maxSkillTiles && availableCells.Count > 0)
        {
            int targetCell = (int) _rng.NextInt64(0, availableCells.Count - 1);
            availableCells[targetCell].Skill = skill;
            Raylib.PlaySound(Theme.skillTileAppear); 
        }
    }
}
