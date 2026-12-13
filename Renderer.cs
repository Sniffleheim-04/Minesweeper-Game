using System.Numerics;
using Raylib_cs;

namespace MarkAndSweep;

public sealed class Renderer
{
    

    public void Draw(
        Board board,
        Layout layout,
        Difficulty difficulty,
        float elapsed,
        (int X, int Y)? hover,
        bool mouseHeldOnGrid,
        float? best,
        bool newBest)
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Theme.Grey);

        DrawToolbar(layout, difficulty);
        DrawHeader(board, layout, elapsed, mouseHeldOnGrid);
        DrawSkillTilesRect(board, layout);
        DrawGrid(board, layout, hover);
        DrawFooter(board, layout, difficulty, elapsed, best, newBest);

        Raylib.EndDrawing();
    }

    #region Toolbar

    private static void DrawToolbar(Layout layout, Difficulty current)
    {
        Raylib.DrawRectangleRec(layout.ToolbarRect, Theme.Toolbar);
        Vector2 mouse = Raylib.GetMousePosition();

        for (int i = 0; i < Difficulty.All.Length; i++)
        {
            Rectangle r = layout.DifficultyButtons[i];
            Difficulty d = Difficulty.All[i];

            bool active = d == current;
            bool hot = Raylib.CheckCollisionPointRec(mouse, r);
            Color fill = active ? Theme.ButtonActive : hot ? Theme.ButtonHover : Theme.Button;

            Raylib.DrawRectangleRec(r, fill);
            Raylib.DrawRectangleLinesEx(r, 1, Theme.Border);
            DrawCenteredText(d.Name, r, 14, Theme.White);
        }
    }

    #endregion

    #region Header

    private static void DrawHeader(Board board, Layout layout, float elapsed, bool grabbing)
    {
        DrawCounter(layout.MineCounter, board.MinesRemaining);
        DrawCounter(layout.TimerRect, Math.Min(999, (int)elapsed));

        DrawMasterVolume(layout.MasterVolume);
    }

    private static void DrawCounter(Rectangle r, int value)
    {
        value = Math.Clamp(value, -99, 999);
        string text = value < 0 ? $"-{-value:00}" : $"{value:000}";

        Raylib.DrawRectangleRec(r, Theme.DisplayBackground);
        Raylib.DrawRectangleLinesEx(r, 2, Theme.BevelDark);
        DrawCenteredText(text, r, 32, Theme.DisplayText);
    }

    private static void DrawMasterVolume(Rectangle r)
    {
        float masterVolume = Raylib.GetMasterVolume();
        bool hover = Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), r);

        switch (masterVolume)
        {
            case 0.0f:
                DrawTexture(Theme.masterVolumeOff, r);
                break;

            case 1.0f:
                DrawTexture(Theme.masterVolumeOn, r);
                break;
        }

        if (hover)
        {
            DrawHoverOverlay(r);
        }
    }

    #endregion

    #region Skill Tiles

    private static void DrawSkillTilesRect(Board board, Layout layout)
    {
        DrawSkillTile(layout.AbilityShield, CellSkill.Shield);
        DrawText(board.SkillShieldCount.ToString(), layout.AbilityShield, 15, (board.SkillShieldCount == board.MaxShieldCount) ? Theme.Yellow : Theme.White);
        
        DrawAbilityDestroyMine(layout.AbilityDestroyTile);
        DrawText(board.DestroyTileCount.ToString(), layout.AbilityDestroyTile, 15, (board.DestroyTileCount == board.MaxDestroyTileCount) ? Theme.Yellow : Theme.White);

        DrawAbilityRevealMines(layout.AbilityRevealRandomTile);
        DrawText(board.RevealMinesCount.ToString(), layout.AbilityRevealRandomTile, 15, (board.RevealMinesCount == board.MaxRevealMinesCount) ? Theme.Yellow : Theme.White);

    }

    private static void DrawSkillTile(Rectangle r, CellSkill skill)
    {
        Vector2 mouse = Raylib.GetMousePosition();
        bool hover = Raylib.CheckCollisionPointRec(mouse, r);

        Texture2D texture = skill switch
        {
            CellSkill.None => Theme.hiddenTexture,
            CellSkill.Shield => Theme.skillTileShieldOn,
            CellSkill.DestroyTile => Theme.skillTileDestroyTileOff,
            CellSkill.RevealRandomMines => Theme.skillTileRevealMinesOn,
            _ => Theme.hiddenTexture
        };

        DrawTexture(texture, r);

        if (hover)
        {
            DrawHoverOverlay(r);
        }
    }

    private static void DrawAbilityDestroyMine(Rectangle r)
    {
        Vector2 mouse = Raylib.GetMousePosition();
        bool hover = Raylib.CheckCollisionPointRec(mouse, r);

        Texture2D texture = Game.ActionState switch
        {
            ActionState.Destroy => Theme.skillTileDestroyTileOn,
            _ => Theme.skillTileDestroyTileOff
        };

        DrawTexture(texture, r);

        if (hover)
        {
            DrawHoverOverlay(r);
        }
    }

    private static void DrawAbilityRevealMines(Rectangle r)
    {
        Vector2 mouse = Raylib.GetMousePosition();
        bool hover = Raylib.CheckCollisionPointRec(mouse, r);

        Texture2D texture = Game.ActionState switch
        {
            ActionState.RevealRandomMines    => Theme.skillTileRevealMinesOn,
            _ => Theme.skillTileRevealMinesOff
        };

        DrawTexture(texture, r);

        if (hover)
        {
            DrawHoverOverlay(r);
        }
    }

    #endregion

    #region Main Grid

    private static void DrawGrid(Board board, Layout layout, (int X, int Y)? hover)
    {
        bool lost = board.Status == GameStatus.Lost;

        for (int x = 0; x < board.Columns; x++)
        {
            for (int y = 0; y < board.Rows; y++)
            {
                Cell cell = board.Cells[x, y];
                Rectangle r = layout.CellRect(x, y);

                if (cell.State == CellState.Revealed)
                {
                    DrawRevealedBackground(r);
                    if (cell.AdjacentMines > 0) DrawNumber(r, cell.AdjacentMines, cell);
                }
                else if (lost && cell.IsMine && cell.State != CellState.Flagged)
                {
                    // Show all remaining mines after a loss.
                    DrawRevealedBackground(r);
                    DrawMine(r);
                }
                else if (lost && cell.State == CellState.Flagged && !cell.IsMine)
                {
                    // Wrong flag: mine drawn with a red cross.
                    DrawRevealedBackground(r);
                    DrawMine(r);
                    DrawCross(r);
                }
                else
                {
                    bool hot = hover.HasValue && hover.Value.X == x && hover.Value.Y == y
                               && board.Status is GameStatus.Ready or GameStatus.Playing;

                    DrawCell(r, raised: hot, cell, board);
                    if (cell.State == CellState.Flagged) DrawFlag(r);
                }
            }
        }
    }

    private static void DrawCell(Rectangle r, bool raised, Cell cell, Board board)
    {
        Texture2D texture = cell.Skill switch
        {
            CellSkill.None => Theme.hiddenTexture,
            CellSkill.Shield => Theme.skillTileShieldImage,
            CellSkill.DestroyTile => Theme.skillTileDestroyTile,
            CellSkill.RevealRandomMines => Theme.skillTileRevealMines,
            _ => Theme.hiddenTexture
        };

        DrawTexture(texture, r);

        // Check if cursor is hovering over tile
        if (raised)
        {
            if (board.Status is GameStatus.Ready || board.Status is GameStatus.Playing)
            {
                DrawHoverOverlay(r);
            }
        }
    }

    private static void DrawRevealedBackground(Rectangle r)
    {
        DrawTexture(Theme.openTexture, r);
    }

    private static void DrawNumber(Rectangle r, int n, Cell cell)
    {
        Texture2D texture = n switch
        {
            1 => Theme.num1Texture,
            2 => Theme.num2Texture,
            3 => Theme.num3Texture,
            4 => Theme.num4Texture,
            5 => Theme.num5Texture,
            6 => Theme.num6Texture,
            7 => Theme.num7Texture,
            8 => Theme.num8Texture,
            _ => default
        };

        Texture2D unknownTile = Theme.unknownTile;

        if (texture.Id == 0) return;

        if (!cell.IsUnknownTile)
            DrawTexture(texture, r);
        else
            DrawTexture(unknownTile, r);
    }

    private static void DrawFlag(Rectangle r)
    {
        DrawTexture(Theme.flagTexture, r);
    }

    private static void DrawMine(Rectangle r)
    {
        DrawTexture(Theme.mineTexture, r);
    }

    private static void DrawCross(Rectangle r)
    {
        DrawTexture(Theme.wrongTexture, r);
    }

    #endregion

    #region Footer

    private static void DrawFooter(Board board, Layout layout, Difficulty difficulty, float elapsed, float? best, bool newBest)
    {
        Rectangle f = layout.FooterRect;

        string status;
        Color color = Theme.Text;

        switch (board.Status)
        {
            case GameStatus.Won:
                status = $"You win! Cleared in {elapsed:0.0}s" + (newBest ? " - new best!" : "");
                color = Theme.Win;
                break;
            case GameStatus.Lost:
                status = "Boom! Press R or click the face to retry.";
                color = Theme.Lose;
                break;
            case GameStatus.Playing:
                status = "Right-click: flag  |  Click a number: chord";
                break;
            default:
                status = "Click any square to begin. First click is safe.";
                break;
        }

        DrawCenteredText(status, new Rectangle(f.X, f.Y, f.Width, 22), 14, color);

        string bestText = best.HasValue
            ? $"Best ({difficulty.Name}): {best.Value:0.0}s"
            : $"Best ({difficulty.Name}): --";
        DrawCenteredText(bestText, new Rectangle(f.X, f.Y + 22, f.Width, 18), 14, Theme.TextDim);
    }

    #endregion

    #region Helpers

    private static void DrawCenteredText(string text, Rectangle r, int size, Color color)
    {
        int w = Raylib.MeasureText(text, size);
        Raylib.DrawText(text, (int)(r.X + (r.Width - w) / 2), (int)(r.Y + (r.Height - size) / 2), size, color);
    }

    private static void DrawText(string text, Rectangle r, int size, Color color)
    {
        Vector2 pos = new Vector2((int) r.X + 5, (int) r.Y + 5);
        Vector2 posOffset = new Vector2((int) r.X + 5 + 2, (int) r.Y + 5 + 2);
        Raylib.DrawTextEx(Theme.customFont, text, posOffset, size, 2, Theme.Black);
        Raylib.DrawTextEx(Theme.customFont, text, pos, size, 2, color);
    }

    private static void DrawHoverOverlay(Rectangle r)
    {
        Color hoverColor = new Color(255, 255, 255, 75);

        Raylib.DrawRectangleRec(r, hoverColor);
    }

    private static void DrawTexture(Texture2D texture, Rectangle r)
    {
        Raylib.DrawTexturePro(
            texture,
            new Rectangle(0, 0, texture.Width, texture.Height),
            r,
            Vector2.Zero,
            0f,
            Color.White
        );
    }

    #endregion


}
