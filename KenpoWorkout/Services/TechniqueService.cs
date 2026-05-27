using KenpoWorkout.Models;

namespace KenpoWorkout.Services;

public interface ITechniqueService
{
    IReadOnlyList<Technique> AllTechniques { get; }
    IReadOnlyList<Technique> GetByBelt(BeltLevel belt);
    IReadOnlyList<Technique> GetUpTo(BeltLevel belt);
    IReadOnlyList<Technique> GetFrom(BeltLevel belt);
    Technique GetRandom(IReadOnlyList<Technique> pool);
}

public class TechniqueService : ITechniqueService
{
    private readonly List<Technique> _techniques;
    private readonly Random _rng = new();

    public IReadOnlyList<Technique> AllTechniques => _techniques;

    public TechniqueService()
    {
        _techniques = new List<Technique>
        {
            // ── Yellow Belt ──────────────────────────────────────────────
            new() { Name = "Delayed Shield",          Description = "Front right hand lapel grab",                               Belt = BeltLevel.Yellow },
            new() { Name = "Alternating Fist",        Description = "Front two hand push",                                       Belt = BeltLevel.Yellow },
            new() { Name = "Shield of Destruction",   Description = "Front step through left roundhouse punch",                  Belt = BeltLevel.Yellow },
            new() { Name = "Deflecting Pendulum",     Description = "Front right front thrust kick",                             Belt = BeltLevel.Yellow },
            new() { Name = "Captured Twigs",          Description = "Rear bear hug with arms pinned",                           Belt = BeltLevel.Yellow },
            new() { Name = "Lone Kimono",             Description = "Front left hand lapel grab",                               Belt = BeltLevel.Yellow },
            new() { Name = "Obstructing the Club",    Description = "Front right step through overhead club",                   Belt = BeltLevel.Yellow },
            new() { Name = "Fist of Aggression",      Description = "Front two hand lapel grab — pulling in",                  Belt = BeltLevel.Yellow },
            new() { Name = "Attacking Fist",          Description = "Front right step through straight punch",                  Belt = BeltLevel.Yellow },
            new() { Name = "Sword and Hammer",        Description = "Right flank left hand shoulder grab",                      Belt = BeltLevel.Yellow },

            // ── Orange Belt ──────────────────────────────────────────────
            new() { Name = "Clutching Feathers",      Description = "Front left hand hair grab",                                Belt = BeltLevel.Orange },
            new() { Name = "Triggered Salute",        Description = "Front right hand direct push",                             Belt = BeltLevel.Orange },
            new() { Name = "Glancing Salute",         Description = "Front right hand cross push",                              Belt = BeltLevel.Orange },
            new() { Name = "Buckling Branch",         Description = "Front left step through ball kick",                        Belt = BeltLevel.Orange },
            new() { Name = "Crashing Wings",          Description = "Rear bear hug, arms free",                                 Belt = BeltLevel.Orange },
            new() { Name = "Grip of the Serpent",     Description = "Left flank right arm headlock",                            Belt = BeltLevel.Orange },
            new() { Name = "Obscure Wing",            Description = "Left hand shoulder grab from right flank",                 Belt = BeltLevel.Orange },
            new() { Name = "Aggressive Twins",        Description = "Two hand front push, right foot forward",                  Belt = BeltLevel.Orange },
            new() { Name = "Reversing Fist",          Description = "Shuffle left jab from left fighting stance",               Belt = BeltLevel.Orange },
            new() { Name = "Shield and Hammer",       Description = "Shuffle left jab from left fighting stance",               Belt = BeltLevel.Orange },
            new() { Name = "Five Swords",             Description = "Shuffle left jab, right cross combo",                     Belt = BeltLevel.Orange },
            new() { Name = "Raining Claw",            Description = "Shuffle left jab, right uppercut combo",                  Belt = BeltLevel.Orange },
            new() { Name = "Glancing Wing",           Description = "Left jab, right cross, left uppercut to mid-section",     Belt = BeltLevel.Orange },

            // ── Purple Belt ──────────────────────────────────────────────
            new() { Name = "Twirling Wings",          Description = "Rear stiff two hand neck or shoulder grab",                Belt = BeltLevel.Purple },
            new() { Name = "Leaping Crane",           Description = "Front right step through punch",                           Belt = BeltLevel.Purple },
            new() { Name = "Swinging Pendulum",       Description = "Front right step-through roundhouse kick",                 Belt = BeltLevel.Purple },
            new() { Name = "Striking Serpent's Head", Description = "Front bear hug, arms free",                               Belt = BeltLevel.Purple },
            new() { Name = "Evading the Club",        Description = "Front right step through overhead club",                   Belt = BeltLevel.Purple },
            new() { Name = "Checking the Club",       Description = "Front right step through overhead club",                   Belt = BeltLevel.Purple },
            new() { Name = "Crossing Talon",          Description = "Front right cross wrist grab",                             Belt = BeltLevel.Purple },
            new() { Name = "Charging Mace",           Description = "Offensive combination from left fighting stance",          Belt = BeltLevel.Purple },
            new() { Name = "Hammering Mace",          Description = "Offensive combination from left fighting stance",          Belt = BeltLevel.Purple },
            new() { Name = "Returning Mace",          Description = "Offensive combination from left fighting stance",          Belt = BeltLevel.Purple },
            new() { Name = "Hooking Wings",           Description = "Front attempted body lock take down",                      Belt = BeltLevel.Purple },
            new() { Name = "Thrusting Knee",          Description = "Front attempted body lock take down",                      Belt = BeltLevel.Purple },
            new() { Name = "Opposing Circles",        Description = "Front body lock arms free — head left of center",         Belt = BeltLevel.Purple },
            new() { Name = "Collapsing Wedge",        Description = "Front body lock arms free — head right of center",        Belt = BeltLevel.Purple },
            new() { Name = "Glancing Wing II",        Description = "Front body lock arms free variation",                     Belt = BeltLevel.Purple },
        };
    }

    public IReadOnlyList<Technique> GetByBelt(BeltLevel belt) =>
        _techniques.Where(t => t.Belt == belt).ToList();

    public IReadOnlyList<Technique> GetUpTo(BeltLevel belt) =>
        _techniques.Where(t => t.Belt <= belt).ToList();

    public IReadOnlyList<Technique> GetFrom(BeltLevel belt) =>
        _techniques.Where(t => t.Belt >= belt).ToList();

    public Technique GetRandom(IReadOnlyList<Technique> pool) =>
        pool[_rng.Next(pool.Count)];
}
