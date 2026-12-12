using Raylib_cs;

namespace MarkAndSweep;

public enum SoundPriority
    {
        None = 0,
        RevealCell = 1,
        FlagPlace = 2,
        FlagRemove = 3,
        FloodReveal = 4,
        MineExplode = 15,
        Win = 16,
        SkillTileAppear = 5,
        SkillTileGet = 6,
        SkillTileShield = 7,
        SkillTileDestroyTile = 8,
        skillTileRevealMines = 10,
        skillTileRevealMinesWrong = 9
    }

public class SoundManager
{
    private Sound _sound;
    private SoundPriority _pendingSound = SoundPriority.None;

    public void RequestSound(SoundPriority priority)
    {
        if (priority > _pendingSound)
            _pendingSound = priority;
    }

    public void PlayPendingSound()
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

            case SoundPriority.SkillTileDestroyTile:
                PlaySound(SoundPriority.SkillTileDestroyTile);
                break;

            case SoundPriority.skillTileRevealMines:
                PlaySound(SoundPriority.skillTileRevealMines);
                break;

            case SoundPriority.skillTileRevealMinesWrong:
                PlaySound(SoundPriority.skillTileRevealMinesWrong);
                break;
        }

        _pendingSound = SoundPriority.None;
    }

    public void PlaySound(SoundPriority sfx)
    {
        if (Raylib.IsSoundPlaying(_sound))
        {
            Raylib.StopSound(_sound);
        }

        _sound = sfx switch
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
            SoundPriority.SkillTileDestroyTile => Theme.skillTileDestroyTileSound,
            SoundPriority.skillTileRevealMines => Theme.skillTileRevealMinesSound,
            SoundPriority.skillTileRevealMinesWrong => Theme.skillTileRevealMinesWrongSound,
            SoundPriority.None => Theme.cellReveal,
            _ => Theme.cellReveal
        };

        Raylib.PlaySound(_sound);
    }
}