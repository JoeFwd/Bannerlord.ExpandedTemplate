namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

/// <summary>
///     The kinds of mission a hero outfit can be routed for.
/// </summary>
public enum MissionType
{
    FieldBattle,
    Siege,

    /// <summary>
    ///     The besieged side of a sally-out or of a relief-force attack. Native spawns it mounted.
    /// </summary>
    SallyOutBesieged,

    /// <summary>
    ///     The besiegers in a sally-out or a relief-force attack. Native spawns them on foot.
    /// </summary>
    SallyOutBesiegers,

    HideoutAttack,

    /// <summary>
    ///     A stealth mission in a settlement, such as a prison break, a town event or walking a town in disguise.
    /// </summary>
    SettlementStealth
}
