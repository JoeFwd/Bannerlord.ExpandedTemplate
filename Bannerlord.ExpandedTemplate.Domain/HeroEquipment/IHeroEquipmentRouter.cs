using System.Collections.Generic;
using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Model;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;

namespace Bannerlord.ExpandedTemplate.Domain.HeroEquipment;

public interface IHeroEquipmentRouter
{
    /// <summary>
    ///     The slot a hero wears in <paramref name="encounterType" /> encounters, or null when no route is
    ///     registered for it or none of its slots is in <paramref name="filledSlots" />.
    /// </summary>
    HeroEquipmentSlot? ChooseSlot(EncounterType encounterType, IReadOnlyCollection<HeroEquipmentSlot> filledSlots);

    /// <summary>
    ///     Whether a route makes heroes fight in <paramref name="slot" />, so it must accept any battle item.
    /// </summary>
    bool HoldsBattleGear(HeroEquipmentSlot slot);
}
