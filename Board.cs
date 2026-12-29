using Raylib_cs;

namespace MarkAndSweep;

public enum GameStatus
{
    Ready,    // board created, no click yet (mines not placed)
    Playing,
    Won,
    Lost
}

// Pure game logic: no rendering or input in here.
public sealed class Board
{
    private readonly Random _rng;
    private int _revealedSafeCells;

    public int Columns { get; }
    public int Rows { get; }
    public int MineCount { get; set; }
    public Cell[,] Cells { get; }
    public GameStatus Status { get; private set; } = GameStatus.Ready;
    public int FlagsPlaced { get; private set; }
    public int MinesRemaining => MineCount - FlagsPlaced;

    private SoundManager _soundManager;

    // SKILL TILES
    public bool SkillTilesCanBeSpawned = false;
    private int _skillAppearChance = 20;
    public int SkillAppearChance
    {
        get => _skillAppearChance;
        set => _skillAppearChance = Math.Clamp(value, 0, 100);
    }

    private int _skillShieldCount;
    public int MaxShieldCount = 3;
    public int SkillShieldCount
    {
        get => _skillShieldCount;
        set => _skillShieldCount = Math.Clamp(value, 0, MaxShieldCount);
    }

    private int _skillDestroyTileCount;
    public int MaxDestroyTileCount = 3;
    public int DestroyTileCount
    {
        get => _skillDestroyTileCount;
        set => _skillDestroyTileCount = Math.Clamp(value, 0, MaxShieldCount);
    }

    private int _skillRevealMinesCount;
    public int MaxRevealMinesCount = 3;
    public int RevealMinesCount
    {
        get => _skillRevealMinesCount;
        set => _skillRevealMinesCount = Math.Clamp(value, 0, MaxRevealMinesCount);
    }

    public Board(Difficulty difficulty, Random? rng = null)
    {
        Columns = difficulty.Columns;
        Rows = difficulty.Rows;
        MineCount = Math.Min(difficulty.Mines, Columns * Rows - 1);
        _rng = rng ?? new Random();
        _soundManager = new SoundManager();

        Cells = new Cell[Columns, Rows];
        for (int x = 0; x < Columns; x++)
            for (int y = 0; y < Rows; y++)
                Cells[x, y] = new Cell();
    }

    public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Columns && y < Rows;

    // ---------------------------------------------------------------- actions

    // Toggle flag on a hidden cell
    public void ToggleFlag(int x, int y)
    {
        if (!InBounds(x, y) || Status is GameStatus.Won or GameStatus.Lost) return;

        Cell cell = Cells[x, y];
        switch (cell.State)
        {
            case CellState.Hidden:
                cell.State = CellState.Flagged;
                _soundManager.PlaySound(SoundPriority.FlagPlace);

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
                _soundManager.PlaySound(SoundPriority.FlagRemove);
                FlagsPlaced--;
                break;
        }
    }

    // Called when the user presses left mouse button on a hidden cell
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
        _soundManager.PlayPendingSound();
    }

    public void DestroyTile(int x, int y)
    {
        if (!InBounds(x, y) || Status is GameStatus.Won or GameStatus.Lost) return;
        if (Cells[x, y].State != CellState.Hidden) return;   
        Cell cell = Cells[x, y];
        if (Status == GameStatus.Ready)
        {
            PlaceMines(x, y);
            Status = GameStatus.Playing;
        }

        DestroyTileCount--;
        if (cell.IsMine)
        {
            _soundManager.RequestSound(SoundPriority.SkillTileShield);
            MineCount--;
            cell.IsMine = false;
            UpdateAdjacentMineCount();
        }

        if (Status != GameStatus.Playing) return;
        if (cell.State != CellState.Hidden) return;

        FloodRevealDestroy(x, y);
        CheckWin();

        

        InsertSkillTile(x, y);
        SkillTilesCanBeSpawned = true;
        UpdateAdjacentMineCount();
        _soundManager.PlayPendingSound();
    }

    // Called when the user presses left mouse button on a revealed number whose adjacent flag count matches the number,
    // reveal every remaining hidden neighbour at once.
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
            _soundManager.PlayPendingSound();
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
                _soundManager.RequestSound(SoundPriority.SkillTileShield);
                SkillShieldCount--;
                MineCount--;
                cell.IsMine = false;
                UpdateAdjacentMineCount();
                FloodRevealDestroy(x, y);
                return;
                
            } else
            {
                cell.Exploded = true;
                _soundManager.RequestSound(SoundPriority.MineExplode);
                Status = GameStatus.Lost;
                Console.WriteLine("BOOOOM! YOU LOST!");
                return;
            }
        }

        FloodReveal(x, y);
    }

    // Iterative flood fill (no recursion, so Expert boards can't overflow the stack)
    private void FloodReveal(int startX, int startY)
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
                case CellSkill.DestroyTile:
                    DestroyTileCount++;
                    break;
                case CellSkill.RevealRandomMines:
                    RevealMinesCount++;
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
            _soundManager.RequestSound(SoundPriority.SkillTileGet);
        else if (floodSoundThreshold > 1)
            _soundManager.RequestSound(SoundPriority.FloodReveal);
        else
            _soundManager.RequestSound(SoundPriority.RevealCell);
    }

    private void FloodRevealDestroy(int startX, int startY)
    {
        var stack = new Stack<(int X, int Y)>();
        stack.Push((startX, startY));
        var cellTraversed = new List<(int X, int Y)>();

        bool firstIter = true;
        
        while (stack.Count > 0)
        {
            var (x, y) = stack.Pop();
            if (cellTraversed.Contains((x, y))) continue;
            cellTraversed.Add((x, y));

            Cell cell = Cells[x, y];
            if (cell.IsMine) continue;

            if (cell.State != CellState.Revealed)
            {
                _revealedSafeCells++;
            }

            CellSkill temp = cell.RevealCell(); // Returns the cell skill

            switch (temp)
            {
                case CellSkill.Shield:
                    SkillShieldCount++;
                    break;
                case CellSkill.DestroyTile:
                    DestroyTileCount++;
                    break;
                case CellSkill.RevealRandomMines:
                    RevealMinesCount++;
                    break;
                default:
                    break;
            }
            
            if (cell.Skill != CellSkill.None) cell.Skill = CellSkill.None;

            

            if (cell.AdjacentMines != 0 && !firstIter) continue;
            firstIter = false;
            foreach (var (nx, ny) in Neighbors(x, y))
                if (Cells[nx, ny].State == CellState.Hidden || Cells[nx, ny].State == CellState.Revealed)
                    stack.Push((nx, ny));

        }

        if (Game.ActionState == ActionState.Destroy)
            _soundManager.RequestSound(SoundPriority.SkillTileDestroyTile);
    }

    public void FloodRevealMines(int startX, int startY)
    {
        if (!InBounds(startX, startY) || Status is GameStatus.Won or GameStatus.Lost) return;
        if (Cells[startX, startY].State != CellState.Hidden) return;

        RevealMinesCount--;
        var stack = new Stack<(int X, int Y)>();
        stack.Push((startX, startY));

        bool isMine = true;
        bool firstIter = true;

        while (stack.Count > 0)
        {
            var (x, y) = stack.Pop();
            Cell cell = Cells[x, y];
            
            if (!cell.IsMine && firstIter)
            {
                isMine = false;
                FloodReveal(x, y);
                break;
            }

            if (cell.State == CellState.Flagged) continue;

            cell.State = CellState.Flagged;
            cell.Skill = CellSkill.None;
            FlagsPlaced++;

            firstIter = false;
            foreach (var (nx, ny) in Neighbors(x, y))
                if (Cells[nx, ny].State != CellState.Flagged && Cells[nx, ny].IsMine)
                    stack.Push((nx, ny));
        }

        if (isMine)
            _soundManager.RequestSound(SoundPriority.skillTileRevealMines);
        else
            _soundManager.RequestSound(SoundPriority.skillTileRevealMinesWrong);

        _soundManager.PlayPendingSound();
        CheckWin();
    }

    private void CheckWin()
    {
        if (Status != GameStatus.Playing) return;

        Console.WriteLine($"{_revealedSafeCells} == {Columns * Rows - MineCount}");
        if (_revealedSafeCells != Columns * Rows - MineCount) return;

        Status = GameStatus.Won;
        _soundManager.RequestSound(SoundPriority.Win);

        // Auto-flag all mines as the victory state.
        foreach (Cell cell in Cells)
        {
            if (cell.IsMine && cell.State != CellState.Flagged)
                cell.State = CellState.Flagged;
            if (cell.IsUnknownTile)
                cell.IsUnknownTile = false;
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
        if (Status != GameStatus.Playing || Status == GameStatus.Won || Status == GameStatus.Lost) return;
        if (!SkillTilesCanBeSpawned) return;
        if (chance >= SkillAppearChance) return;

        List<Cell> availableCells = [];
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
