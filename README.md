# Mark-and-Sweep (Minesweeper in C# + raylib-cs)

## Run it

Requires the .NET 8 SDK (or newer; change `TargetFramework` in the .csproj if needed).

```
cd MarkAndSweep
dotnet run
```

If the pinned Raylib-cs version can't be restored, run `dotnet add package Raylib-cs` to pull the latest.

## Features

Uses base minesweeper mechanic with the addition of interesting abilities called 'Skill Tiles' to add more flavor to a typical game of minesweeper.

| Skill                          | Description                              |
|--------------------------------|------------------------------------------|
| ![sample-image](assets/images/skill_destroy_tile_off.png) Destroy Tile | When active, allows the player to destroy a single tile, regardless of whether it has a mine or not (Consumes 1 charge). |
|![sample-image](assets/images/skill_reveal_mines_off.png) Reveal Mines | When active, allows the player to click on a mine to immediately flag target mine and chain towards adjacent mines (Consumes 1 charge). |
| ![sample-image](assets/images/skill_shield_on.png) Shield | Always active, if the player has a charge and accidentally clicks on a mine, consumes a charge in order to destroy the mine instead. |

Moreover, ![sample-image](assets/images/unknown_tile.png) hidden tiles exist to abstract the number of adjacent mines which allows for difficulty in the game and incentivises players to be more careful and strategic when utilizing skill tiles.


## Controls

| Input                          | Action                                   |
|--------------------------------|------------------------------------------|
| Left click (hidden cell)       | Reveal (first click is always safe)      |
| Right click                    | Flag / unflag                            |
| Left click on a number, or middle click | Chord (open neighbours when flags match) |
| Smiley face, `R`        | New game                                 |
| `F1` / `F2` / `F3` or toolbar     | Beginner / Intermediate / Expert         |
| `1`, `3` or button | Flag Reveal, Destroy Tile |

## Files

| File             | Responsibility                                          |
|------------------|---------------------------------------------------------|
| `Program.cs`     | Entry point                                             |
| `Game.cs`        | Window, game loop, input, timer                         |
| `Board.cs`       | Game rules: mine placement, flood fill, flags, chording, win/lose |
| `Cell.cs`        | Cell data model                                         |
| `Difficulty.cs`  | Beginner / Intermediate / Expert presets                |
| `Layout.cs`      | Window geometry and mouse hit testing                   |
| `Renderer.cs`    | All drawing (grid, flags, mines, face, counters)        |
| `Theme.cs`       | Colour palette                                          |
| `HighScores.cs`  | Best times saved per difficulty                         |
| `SoundManager.cs`  | Handles sound priority and playing sound                        |

Best times are stored in `highscores.txt` under your local app data folder.

# Sample Image
![sample-image](assets/images/overview.png)