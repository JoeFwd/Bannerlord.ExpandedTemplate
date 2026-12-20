using System.Collections.Generic;
using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Model;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;
using Bannerlord.ExpandedTemplate.Domain.Logging.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.ExpandedTemplate.Integration.HeroEquipment;

/// <summary>
///     Re-dresses player clan heroes whom native stealth missions (hideouts, prison breaks, events) put into their
///     stealth outfit, following the route for stealth encounters.
/// </summary>
public sealed class StealthOutfitRouteLogic : MissionLogic, IMissionListener
{
    private readonly IHeroEquipmentRouter _heroEquipmentRouter;
    private readonly PlayerClanHeroFinder _playerClanHeroFinder;
    private readonly HeroEquipmentSets _heroEquipmentSets;
    private readonly ILogger _logger;
    private readonly HashSet<Agent> _agentsInStealthOutfit = new();

    public StealthOutfitRouteLogic(IHeroEquipmentRouter heroEquipmentRouter,
        PlayerClanHeroFinder playerClanHeroFinder,
        HeroEquipmentSets heroEquipmentSets,
        ILoggerFactory loggerFactory)
    {
        _heroEquipmentRouter = heroEquipmentRouter;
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

        HeroEquipmentSlot? slot =
            _heroEquipmentRouter.ChooseSlot(EncounterType.Stealth, _heroEquipmentSets.FindFilled(hero));

        if (slot == null || slot == HeroEquipmentSlot.Stealth)
        {
            return;
        }

        agent.UpdateSpawnEquipmentAndRefreshVisuals(
            _heroEquipmentSets.CopyFor(hero, slot.Value, EncounterType.Stealth));
        _logger.Debug($"Hero '{hero.StringId}' wears their {slot} equipment instead of their stealth outfit.");
    }

    private Hero? FindHeroInOwnStealthOutfit(Agent agent)
    {
        Hero? hero = _playerClanHeroFinder.Find(agent.Character);

        return hero != null && ReferenceEquals(agent.SpawnEquipment, hero.StealthEquipment) ? hero : null;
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
