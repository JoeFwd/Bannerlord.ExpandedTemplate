using Bannerlord.ExpandedTemplate.Domain.HeroOutfits;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;
using Bannerlord.ExpandedTemplate.Domain.Logging.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.ExpandedTemplate.Integration.HeroOutfits;

/// <summary>
///     Spawns player clan heroes in the outfit routed for the current mission.
/// </summary>
public sealed class HeroSpawnEquipmentRouter
{
    private readonly IHeroOutfitRouteFinder _heroOutfitRouteFinder;
    private readonly HeroMissionTypeFinder _heroMissionTypeFinder;
    private readonly OutfitPlanner _outfitPlanner;
    private readonly PlayerClanHeroFinder _playerClanHeroFinder;
    private readonly HeroEquipmentSets _heroEquipmentSets;
    private readonly ILogger _logger;

    public HeroSpawnEquipmentRouter(IHeroOutfitRouteFinder heroOutfitRouteFinder,
        HeroMissionTypeFinder heroMissionTypeFinder,
        OutfitPlanner outfitPlanner,
        PlayerClanHeroFinder playerClanHeroFinder,
        HeroEquipmentSets heroEquipmentSets,
        ILoggerFactory loggerFactory)
    {
        _heroOutfitRouteFinder = heroOutfitRouteFinder;
        _heroMissionTypeFinder = heroMissionTypeFinder;
        _outfitPlanner = outfitPlanner;
        _playerClanHeroFinder = playerClanHeroFinder;
        _heroEquipmentSets = heroEquipmentSets;
        _logger = loggerFactory.CreateLogger<HeroSpawnEquipmentRouter>();
    }

    public void Route(AgentBuildData agentBuildData)
    {
        Hero? hero = _playerClanHeroFinder.Find(agentBuildData.AgentCharacter);

        if (hero == null || Mission.Current == null)
        {
            return;
        }

        // Equipment chosen by mission code, such as tournament or arena gear, stays. The game's disguise is the
        // exception: it is how native dresses the player for settlement stealth, which a route may choose instead.
        if (agentBuildData.AgentOverridenSpawnEquipment != null && !IsDisguisedPlayer(hero))
        {
            return;
        }

        BattleSideEnum heroSide = agentBuildData.AgentTeam?.Side ?? BattleSideEnum.None;
        MissionType? missionType = _heroMissionTypeFinder.Find(Mission.Current, heroSide);
        HeroOutfitRoute? route = missionType == null ? null : _heroOutfitRouteFinder.Find(missionType.Value);

        if (route == null)
        {
            return;
        }

        OutfitPlan plan = _outfitPlanner.Plan(route.Value, _heroEquipmentSets.ReadContents(hero, route.Value.Outfit));
        Equipment equipment =
            _heroEquipmentSets.Compose(hero, plan, _heroEquipmentSets.EquipmentTypeFor(missionType));
        agentBuildData.FixedEquipment(true).Equipment(equipment);

        _logger.Debug($"Hero '{hero.StringId}' spawns with {plan.WeaponsFrom} weapons and {plan.ArmourFrom} armour " +
                      $"for a {missionType} mission.");
    }

    private static bool IsDisguisedPlayer(Hero hero)
    {
        return hero == Hero.MainHero && Campaign.Current.IsMainHeroDisguised;
    }
}
