using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits;

/// <summary>
///     Tells which kind of mission a hero is in.
/// </summary>
public sealed class MissionTypeRule
{
    /// <summary>
    ///     The mission type for <paramref name="facts" />, or null for a peaceful visit.
    /// </summary>
    public MissionType? Classify(MissionFacts facts)
    {
        // Native reports a relief-force attack as a siege battle, but spawns it like a sally-out: the besieged side
        // mounted, the besiegers on foot. So sally-outs are told apart first, by side.
        if (facts.IsSallyOut)
        {
            return facts.IsHeroOnBesiegedSide ? MissionType.SallyOutBesieged : MissionType.SallyOutBesiegers;
        }

        if (facts.IsSiegeBattle)
        {
            return MissionType.Siege;
        }

        // Native hideout missions run in stealth mode too, so hideouts come before settlement stealth.
        if (facts.IsHideout)
        {
            return MissionType.HideoutAttack;
        }

        if (facts.IsStealthMode || facts.IsPlayerDisguised)
        {
            return MissionType.SettlementStealth;
        }

        return facts.IsFriendly ? null : MissionType.FieldBattle;
    }
}
