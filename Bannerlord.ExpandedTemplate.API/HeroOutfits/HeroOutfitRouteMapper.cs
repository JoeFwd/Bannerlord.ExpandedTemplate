using System;
using DomainHeroOutfit = Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model.HeroOutfit;
using DomainHeroOutfitRoute = Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model.HeroOutfitRoute;
using DomainMissionType = Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model.MissionType;

namespace Bannerlord.ExpandedTemplate.API.HeroOutfits;

/// <summary>
///     Maps the API's outfit types to the domain's, so the two can change apart.
/// </summary>
public sealed class HeroOutfitRouteMapper
{
    public DomainMissionType Map(MissionType missionType) => missionType switch
    {
        MissionType.FieldBattle => DomainMissionType.FieldBattle,
        MissionType.Siege => DomainMissionType.Siege,
        MissionType.SallyOutBesieged => DomainMissionType.SallyOutBesieged,
        MissionType.SallyOutBesiegers => DomainMissionType.SallyOutBesiegers,
        MissionType.HideoutAttack => DomainMissionType.HideoutAttack,
        MissionType.SettlementStealth => DomainMissionType.SettlementStealth,
        _ => throw new ArgumentOutOfRangeException(nameof(missionType), missionType, null)
    };

    public DomainHeroOutfit Map(Outfit outfit) => outfit switch
    {
        Outfit.Battle => DomainHeroOutfit.Battle,
        Outfit.Civilian => DomainHeroOutfit.Civilian,
        Outfit.Stealth => DomainHeroOutfit.Stealth,
        _ => throw new ArgumentOutOfRangeException(nameof(outfit), outfit, null)
    };

    public DomainHeroOutfitRoute Map(Outfit outfit, Outfit? fillEmptyGroupsFrom) =>
        new(Map(outfit), fillEmptyGroupsFrom == null ? null : Map(fillEmptyGroupsFrom.Value));
}
