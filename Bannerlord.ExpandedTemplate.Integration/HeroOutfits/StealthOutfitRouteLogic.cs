using System.Collections.Generic;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;
using Bannerlord.ExpandedTemplate.Domain.Logging.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.ExpandedTemplate.Integration.HeroOutfits;

/// <summary>
///     Re-dresses player clan heroes whom native stealth missions (hideouts, prison breaks, events) put into their
///     own stealth outfit: into the outfit routed for the mission, or into their battle outfit when the stealth outfit
///     is empty.
/// </summary>
public sealed class StealthOutfitRouteLogic : MissionLogic, IMissionListener
{
    private readonly IHeroOutfitRouteFinder _heroOutfitRouteFinder;
    private readonly HeroMissionTypeFinder _heroMissionTypeFinder;
    private readonly OutfitPlanner _outfitPlanner;
    private readonly PlayerClanHeroFinder _playerClanHeroFinder;
    private readonly HeroEquipmentSets _heroEquipmentSets;
    private readonly ILogger _logger;
    private readonly HashSet<Agent> _agentsInStealthOutfit = new();

    public StealthOutfitRouteLogic(IHeroOutfitRouteFinder heroOutfitRouteFinder,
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
        _logger = loggerFactory.CreateLogger<StealthOutfitRouteLogic>();
    }

    public override void OnBehaviorInitialize()
    {
        base.OnBehaviorInitialize();
        Mission.AddListener(this);
    }

    public override void OnRemoveBehavior()
    {
        Mission.RemoveListener(this);
        base.OnRemoveBehavior();
    }

    // Native dresses a hero for stealth by handing their own StealthEquipment to
    // Agent.UpdateSpawnEquipmentAndRefreshVisuals, which raises this event. Re-dressing inside the event would
    // re-enter that method halfway through, so the agent waits for the next tick.
    public void OnEquipItemsFromSpawnEquipment(Agent agent, Agent.CreationType creationType)
    {
        if (FindHeroInOwnStealthOutfit(agent) != null)
        {
            _agentsInStealthOutfit.Add(agent);
        }
    }

    public override void OnMissionTick(float dt)
    {
        if (_agentsInStealthOutfit.Count == 0)
        {
            return;
        }

        var agents = new List<Agent>(_agentsInStealthOutfit);
        _agentsInStealthOutfit.Clear();

        foreach (Agent agent in agents)
        {
            Redress(agent);
        }
    }

    private void Redress(Agent agent)
    {
        Hero? hero = agent.IsActive() ? FindHeroInOwnStealthOutfit(agent) : null;

        if (hero == null)
        {
            return;
        }

        // Without a route the stealth outfit stays, unless it is empty.
        MissionType? missionType = _heroMissionTypeFinder.Find(Mission, agent.Team?.Side ?? BattleSideEnum.None);
        HeroOutfitRoute route = (missionType == null ? null : _heroOutfitRouteFinder.Find(missionType.Value)) ??
                                new HeroOutfitRoute(HeroOutfit.Stealth);
        OutfitPlan plan = _outfitPlanner.Plan(route, _heroEquipmentSets.ReadContents(hero, route.Outfit));

        if (plan.IsWhole(HeroOutfit.Stealth))
        {
            return;
        }

        // Native tints heroes near-black before dressing them for stealth. The new outfit wears the team's colours,
        // which the visuals refresh below applies.
        if (agent.Team != null)
        {
            agent.SetClothingColor1(agent.Team.Color);
            agent.SetClothingColor2(agent.Team.Color2);
        }

        agent.UpdateSpawnEquipmentAndRefreshVisuals(
            _heroEquipmentSets.Compose(hero, plan, _heroEquipmentSets.EquipmentTypeFor(missionType)));

        _logger.Debug($"Hero '{hero.StringId}' wears {plan.WeaponsFrom} weapons and {plan.ArmourFrom} armour " +
                      $"instead of their stealth outfit for a {missionType} mission.");
    }

    private Hero? FindHeroInOwnStealthOutfit(Agent agent)
    {
        Hero? hero = _playerClanHeroFinder.Find(agent.Character);

        return hero != null && _heroEquipmentSets.IsOwnStealthOutfit(hero, agent.SpawnEquipment) ? hero : null;
    }

    void IMissionListener.OnEquipItemsFromSpawnEquipmentBegin(Agent agent, Agent.CreationType creationType)
    {
    }

    void IMissionListener.OnEndMission()
    {
    }

    void IMissionListener.OnMissionModeChange(MissionMode oldMissionMode, bool atStart)
    {
    }

    void IMissionListener.OnConversationCharacterChanged()
    {
    }

    void IMissionListener.OnResetMission()
    {
    }

    void IMissionListener.OnDeploymentPlanMade(Team team, bool isFirstPlan)
    {
    }
}
