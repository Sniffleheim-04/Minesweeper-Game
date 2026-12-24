
using Raylib_cs;

namespace MarkAndSweep;

// Pixel Art Assets: Minesweeper Pixel Kit by Infi76
// Source: https://infi76.itch.io/minesweeper-pixel-kit

public static class Theme
{
    // =========================================================
    // COLORS
    // =========================================================

    // General UI
    public static readonly Color Background = new(192, 192, 192, 255);
    public static readonly Color Toolbar = new(60, 63, 70, 255);
    public static readonly Color Button = new(88, 92, 102, 255);
    public static readonly Color ButtonHover = new(110, 115, 128, 255);
    public static readonly Color ButtonActive = new(52, 120, 200, 255);
    public static readonly Color Border = new(30, 32, 36, 255);

    // Bevels
    public static readonly Color BevelLight = new(255, 255, 255, 255);
    public static readonly Color BevelDark = new(123, 123, 123, 255);

    // Board
    public static readonly Color HiddenCell = new(192, 192, 192, 255);
    public static readonly Color HoverCell = new(210, 210, 210, 255);
    public static readonly Color RevealedCell = new(222, 222, 222, 255);
    public static readonly Color CellGrid = new(150, 150, 150, 255);
    public static readonly Color ExplodedCell = new(230, 60, 60, 255);

    // Basic colors
    public static readonly Color Black = new(0, 0, 0, 255);
    public static readonly Color Grey = new(160, 165, 180, 255);
    public static readonly Color White = new(255, 255, 255, 255);
    public static readonly Color Red = new(220, 30, 30, 255);
    public static readonly Color Yellow = new(255, 215, 0, 255);
    public static readonly Color Orange = new(255, 165, 0, 255);

    // Displays
    public static readonly Color DisplayBackground = new(20, 0, 0, 255);
    public static readonly Color DisplayText = new(255, 40, 40, 255);

    // Text and game states
    public static readonly Color Text = new(30, 30, 30, 255);
    public static readonly Color TextDim = new(90, 90, 90, 255);
    public static readonly Color Win = new(20, 130, 40, 255);
    public static readonly Color Lose = new(190, 30, 30, 255);

    /// <summary>
    /// Classic Minesweeper number colors.
    /// Index corresponds to the number of adjacent mines (0 is unused).
    /// </summary>
    public static readonly Color[] NumberColors =
    {
        new(0, 0, 0, 255),
        new(0, 0, 255, 255),
        new(0, 128, 0, 255),
        new(255, 0, 0, 255),
        new(0, 0, 128, 255),
        new(128, 0, 0, 255),
        new(0, 128, 128, 255),
        new(0, 0, 0, 255),
        new(128, 128, 128, 255)
    };


    // =========================================================
    // TEXTURES
    // =========================================================

    // Game elements
    public static Texture2D explodedTexture;
    public static Texture2D flagTexture;
    public static Texture2D hiddenTexture;
    public static Texture2D hoverTexture;
    public static Texture2D mineTexture;
    public static Texture2D openTexture;
    public static Texture2D questionTexture;
    public static Texture2D wrongTexture;
    public static Texture2D unknownTile;

    // Face sprites
    public static Texture2D faceCoolTexture;
    public static Texture2D faceDeadTexture;
    public static Texture2D faceHappyTexture;
    public static Texture2D faceWowTexture;

    // Number sprites
    public static Texture2D num1Texture;
    public static Texture2D num2Texture;
    public static Texture2D num3Texture;
    public static Texture2D num4Texture;
    public static Texture2D num5Texture;
    public static Texture2D num6Texture;
    public static Texture2D num7Texture;
    public static Texture2D num8Texture;

    // Skill sprites
    public static Texture2D skillTileShieldImage;
    public static Texture2D skillTileShieldOn;
    public static Texture2D skillTileShieldImagePassive;

    public static Texture2D skillTileDestroyTile;
    public static Texture2D skillTileDestroyTileOn;
    public static Texture2D skillTileDestroyTileOff;

    public static Texture2D skillTileRevealMines;
    public static Texture2D skillTileRevealMinesOn;
    public static Texture2D skillTileRevealMinesOff;

    // Volume sprites
    public static Texture2D masterVolumeOn;
    public static Texture2D masterVolumeOff;

    // Application icon
    public static Image icon;


    // =========================================================
    // TEXTURE INITIALIZATION
    // =========================================================

    public static void InitTextures()
    {
        // Game elements
        explodedTexture = Raylib.LoadTexture("assets/images/exploded.png");
        flagTexture = Raylib.LoadTexture("assets/images/flag.png");
        hiddenTexture = Raylib.LoadTexture("assets/images/hidden.png");
        hoverTexture = Raylib.LoadTexture("assets/images/hover.png");
        mineTexture = Raylib.LoadTexture("assets/images/mine.png");
        openTexture = Raylib.LoadTexture("assets/images/open.png");
        questionTexture = Raylib.LoadTexture("assets/images/question.png");
        wrongTexture = Raylib.LoadTexture("assets/images/wrong.png");
        unknownTile = Raylib.LoadTexture("assets/images/unknown_tile.png");

        // Face sprites
        faceCoolTexture = Raylib.LoadTexture("assets/images/face_cool.png");
        faceDeadTexture = Raylib.LoadTexture("assets/images/face_dead.png");
        faceHappyTexture = Raylib.LoadTexture("assets/images/face_happy.png");
        faceWowTexture = Raylib.LoadTexture("assets/images/face_wow.png");

        // Number sprites
        num1Texture = Raylib.LoadTexture("assets/images/num_1.png");
        num2Texture = Raylib.LoadTexture("assets/images/num_2.png");
        num3Texture = Raylib.LoadTexture("assets/images/num_3.png");
        num4Texture = Raylib.LoadTexture("assets/images/num_4.png");
        num5Texture = Raylib.LoadTexture("assets/images/num_5.png");
        num6Texture = Raylib.LoadTexture("assets/images/num_6.png");
        num7Texture = Raylib.LoadTexture("assets/images/num_7.png");
        num8Texture = Raylib.LoadTexture("assets/images/num_8.png");

        // Skill sprites
        skillTileShieldImage = Raylib.LoadTexture("assets/images/skill_shield.png");
        skillTileShieldOn = Raylib.LoadTexture("assets/images/skill_shield_on.png");
        skillTileShieldImagePassive = Raylib.LoadTexture("assets/images/skill_shield_passive.png");

        skillTileDestroyTile = Raylib.LoadTexture("assets/images/skill_destroy_tile.png");
        skillTileDestroyTileOn = Raylib.LoadTexture("assets/images/skill_destroy_tile_on.png");
        skillTileDestroyTileOff = Raylib.LoadTexture("assets/images/skill_destroy_tile_off.png");

        skillTileRevealMines = Raylib.LoadTexture("assets/images/skill_reveal_mines.png");
        skillTileRevealMinesOn = Raylib.LoadTexture("assets/images/skill_reveal_mines_on.png");
        skillTileRevealMinesOff = Raylib.LoadTexture("assets/images/skill_reveal_mines_off.png");

        // Volume sprites
        masterVolumeOn = Raylib.LoadTexture("assets/images/master_volume_on.png");
        masterVolumeOff = Raylib.LoadTexture("assets/images/master_volume_off.png");

        // Application icon
        icon = Raylib.LoadImage("assets/images/mine.png");
    }


    // =========================================================
    // SOUNDS
    // =========================================================

    public static Sound cellReveal;
    public static Sound floodReveal;
    public static Sound flagPlace;
    public static Sound flagRemove;
    public static Sound mineExplode;
    public static Sound win;

    // Skill sounds
    public static Sound skillTileAppear;
    public static Sound skillTileGet;
    public static Sound skillTileShield;
    public static Sound skillTileRevealMinesSound;
    public static Sound skillTileRevealMinesWrongSound;
    public static Sound skillTileDestroyTileSound;


    // =========================================================
    // SOUND INITIALIZATION
    // =========================================================

    public static void InitSoundAssets()
    {
        cellReveal = Raylib.LoadSound("assets/sound/cell_reveal.wav");
        floodReveal = Raylib.LoadSound("assets/sound/flood_reveal.wav");
        flagPlace = Raylib.LoadSound("assets/sound/flag_place.wav");
        flagRemove = Raylib.LoadSound("assets/sound/flag_remove.wav");
        mineExplode = Raylib.LoadSound("assets/sound/mine_explode.wav");
        win = Raylib.LoadSound("assets/sound/win.wav");

        // Skill sounds
        skillTileAppear = Raylib.LoadSound("assets/sound/skill_tile_appear.wav");
        skillTileGet = Raylib.LoadSound("assets/sound/skill_tile_get.wav");
        skillTileShield = Raylib.LoadSound("assets/sound/skill_tile_shield.wav");
        skillTileRevealMinesSound = Raylib.LoadSound("assets/sound/skill_reveal_mines.wav");
        skillTileRevealMinesWrongSound = Raylib.LoadSound("assets/sound/skill_reveal_mines_wrong.wav");
        skillTileDestroyTileSound = Raylib.LoadSound("assets/sound/skill_destroy_tile.wav");
    }


    // =========================================================
    // FONTS
    // =========================================================

    public static Font customFont;

    public static void InitFontAssets()
    {
        customFont = Raylib.LoadFontEx("assets/fonts/PIXELFONT.ttf", 48, null, 0);
        Raylib.SetTextureFilter(customFont.Texture, TextureFilter.Bilinear);
    }
}
