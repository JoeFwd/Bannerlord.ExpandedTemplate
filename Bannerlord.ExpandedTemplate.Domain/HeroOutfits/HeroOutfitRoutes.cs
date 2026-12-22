using System.Collections.Generic;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits;

/// <summary>
///     The outfit heroes wear in each kind of mission where a mod chose one.
/// </summary>
public sealed class HeroOutfitRoutes : IHeroOutfitRouteRegistry, IHeroOutfitRouteFinder, IFightingOutfitFinder
{
    // In enum order, so that the first fighting mission type wins when several routes use the same outfit.
    private static readonly MissionType[] FightingMissionTypes =
    {
        MissionType.FieldBattle,
        MissionType.Siege,
        MissionType.SallyOutBesieged,
        MissionType.SallyOutBesiegers,
        MissionType.HideoutAttack
    };

    private readonly Dictionary<MissionType, HeroOutfitRoute> _routeByMissionType = new();

    public void Route(MissionType missionType, HeroOutfitRoute route)
    {
        _routeByMissionType[missionType] = route;
    }

    public HeroOutfitRoute? Find(MissionType missionType) =>
        _routeByMissionType.TryGetValue(missionType, out HeroOutfitRoute route) ? route : null;

    public HeroOutfitRoute? FindFightingRoute(HeroOutfit outfit)
    {
        foreach (MissionType missionType in FightingMissionTypes)
        {
            if (_routeByMissionType.TryGetValue(missionType, out HeroOutfitRoute route) && route.Outfit == outfit)
            {
                return route;
            }
        }

        return null;
    }
}
