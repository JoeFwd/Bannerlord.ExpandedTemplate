using System.Collections.Generic;
using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Model;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;

namespace Bannerlord.ExpandedTemplate.Domain.HeroEquipment;

public interface IHeroEquipmentRouteRegistry
{
    /// <summary>
    ///     Makes heroes whose equipment the mod does not override wear the first filled slot of
    ///     <paramref name="slots" /> in <paramref name="encounterType" /> encounters. Replaces any earlier route
    ///     for that encounter type.
    /// </summary>
    void Route(EncounterType encounterType, IReadOnlyList<HeroEquipmentSlot> slots);
}
