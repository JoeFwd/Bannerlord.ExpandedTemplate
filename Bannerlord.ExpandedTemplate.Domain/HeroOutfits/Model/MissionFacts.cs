namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

/// <summary>
///     What the game says about the current mission, from the point of view of one hero.
/// </summary>
public readonly struct MissionFacts
{
    public MissionFacts(bool isSallyOut, bool isHeroOnBesiegedSide, bool isSiegeBattle, bool isHideout,
        bool isStealthMode, bool isPlayerDisguised, bool isFriendly)
    {
        IsSallyOut = isSallyOut;
        IsHeroOnBesiegedSide = isHeroOnBesiegedSide;
        IsSiegeBattle = isSiegeBattle;
        IsHideout = isHideout;
        IsStealthMode = isStealthMode;
        IsPlayerDisguised = isPlayerDisguised;
        IsFriendly = isFriendly;
    }

    /// <summary>
    ///     Whether the mission is a sally-out or a relief-force attack.
    /// </summary>
    public bool IsSallyOut { get; }

    /// <summary>
    ///     Whether the hero fights for the besieged side, which is the mission's defender side.
    /// </summary>
    public bool IsHeroOnBesiegedSide { get; }

    public bool IsSiegeBattle { get; }

    /// <summary>
    ///     Whether the mission takes place at a hideout.
    /// </summary>
    public bool IsHideout { get; }

    public bool IsStealthMode { get; }

    /// <summary>
    ///     Whether the player walks the settlement in disguise. The game's disguise missions do not run in stealth mode.
    /// </summary>
    public bool IsPlayerDisguised { get; }

    /// <summary>
    ///     Whether the mission is a peaceful visit, such as walking around a town.
    /// </summary>
    public bool IsFriendly { get; }
}
