using Bannerlord.ExpandedTemplate.Domain.HeroOutfits;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.ExpandedTemplate.Integration.HeroOutfits;

/// <summary>
///     Reads the current mission and tells which kind of mission a hero on <c>heroSide</c> is in.
/// </summary>
public sealed class HeroMissionTypeFinder
{
    private readonly MissionTypeRule _missionTypeRule;

    public HeroMissionTypeFinder(MissionTypeRule missionTypeRule)
    {
        _missionTypeRule = missionTypeRule;
    }

    public MissionType? Find(Mission mission, BattleSideEnum heroSide)
    {
        // Sally-out ambushes and relief-force attacks both run a SallyOutMissionController, which spawns the
        // besieged (defender) side mounted and the besiegers on foot.
        bool isSallyOut = mission.GetMissionBehavior<SallyOutMissionController>() != null;

        var facts = new MissionFacts(
            isSallyOut,
            heroSide == BattleSideEnum.Defender,
            mission.IsSiegeBattle,
            IsAtHideout(),
            mission.Mode == MissionMode.Stealth,
            Campaign.Current?.IsMainHeroDisguised == true,
            mission.IsFriendlyMission);

        return _missionTypeRule.Classify(facts);
    }

    private static bool IsAtHideout()
    {
        Settlement? settlement = PlayerEncounter.EncounterSettlement ?? Settlement.CurrentSettlement;

        return settlement?.IsHideout == true;
    }
}
