using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Model;
using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Port;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;
using Bannerlord.ExpandedTemplate.Domain.Logging.Port;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.ExpandedTemplate.Integration.HeroEquipment;

/// <summary>
///     Spawns player clan heroes in the equipment set their route picks for the current encounter.
/// </summary>
public sealed class HeroSpawnEquipmentRouter
{
    private readonly IHeroEquipmentRouter _heroEquipmentRouter;
    private readonly IEncounterTypeProvider _encounterTypeProvider;
    private readonly PlayerClanHeroFinder _playerClanHeroFinder;
    private readonly HeroEquipmentSets _heroEquipmentSets;
    private readonly ILogger _logger;

    public HeroSpawnEquipmentRouter(IHeroEquipmentRouter heroEquipmentRouter,
        IEncounterTypeProvider encounterTypeProvider,
        PlayerClanHeroFinder playerClanHeroFinder,
        HeroEquipmentSets heroEquipmentSets,
        ILoggerFactory loggerFactory)
    {
        _heroEquipmentRouter = heroEquipmentRouter;
        _encounterTypeProvider = encounterTypeProvider;
        _playerClanHeroFinder = playerClanHeroFinder;
        _heroEquipmentSets = heroEquipmentSets;
        _logger = loggerFactory.CreateLogger<HeroSpawnEquipmentRouter>();
    }

    public void Route(AgentBuildData agentBuildData)
    {
        Hero? hero = _playerClanHeroFinder.Find(agentBuildData.AgentCharacter);

        // Equipment chosen by mission code, such as tournament or arena gear, stays.
        if (hero == null || agentBuildData.AgentOverridenSpawnEquipment != null)
        {
            return;
        }

        EncounterType encounterType = _encounterTypeProvider.GetEncounterType();
        HeroEquipmentSlot? slot = _heroEquipmentRouter.ChooseSlot(encounterType, _heroEquipmentSets.FindFilled(hero));

        if (slot == null)
        {
            return;
        }

        agentBuildData.FixedEquipment(true).Equipment(_heroEquipmentSets.CopyFor(hero, slot.Value, encounterType));
        _logger.Debug($"Hero '{hero.StringId}' spawns in their {slot} equipment for a {encounterType} encounter.");
    }
}
