namespace Bannerlord.ExpandedTemplate.API.HeroOutfits;

/// <summary>
///     The kinds of mission <see cref="BannerlordExpandedTemplateApi.UseHeroOutfit" /> can choose an outfit for.
/// </summary>
public enum MissionType
{
    FieldBattle,
    Siege,

    /// <summary>
    ///     The besieged side of a sally-out or of a relief-force attack. The game spawns it mounted.
    /// </summary>
    SallyOutBesieged,

    /// <summary>
    ///     The besiegers in a sally-out or a relief-force attack. The game spawns them on foot.
    /// </summary>
    SallyOutBesiegers,

    HideoutAttack,

    /// <summary>
    ///     A stealth mission in a settlement, such as a prison break, a town event or walking a town in disguise.
    /// </summary>
    SettlementStealth
}
