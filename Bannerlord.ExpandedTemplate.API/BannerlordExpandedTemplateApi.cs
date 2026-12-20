using System.Collections.Generic;
using Bannerlord.ExpandedTemplate.API.Logging;
using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Model;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;
using Bannerlord.ExpandedTemplate.Integration;

namespace Bannerlord.ExpandedTemplate.API;

public class BannerlordExpandedTemplateApi
{
    private ExpandedTemplateSubModule? _expandedTemplateSubModule;
    private readonly List<(EncounterType EncounterType, HeroEquipmentSlot[] Slots)> _heroEquipmentRoutes = new();

    public BannerlordExpandedTemplateApi UseLoggerFactory(ILoggerFactory loggerFactory)
    {
        _expandedTemplateSubModule = new ExpandedTemplateSubModule(new LoggerFactoryAdapter(loggerFactory));
        return this;
    }

    /// <summary>
    ///     Makes the player and their clan's heroes wear the first non-empty set of <paramref name="slots" /> in
    ///     <paramref name="encounterType" /> encounters, e.g. their stealth set in sieges. Without a route they wear
    ///     what the game picks.
    /// </summary>
    public BannerlordExpandedTemplateApi RouteHeroEquipment(EncounterType encounterType,
        params HeroEquipmentSlot[] slots)
    {
        _heroEquipmentRoutes.Add((encounterType, slots));
        return this;
    }

    public void Bind()
    {
        ExpandedTemplateSubModule expandedTemplateSubModule =
            _expandedTemplateSubModule ??= new ExpandedTemplateSubModule();

        foreach ((EncounterType encounterType, HeroEquipmentSlot[] slots) in _heroEquipmentRoutes)
        {
            expandedTemplateSubModule.RouteHeroEquipment(encounterType, slots);
        }

        expandedTemplateSubModule.Inject();
    }
}
