using System.Collections.Generic;
using System.Linq;
using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Model;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;

namespace Bannerlord.ExpandedTemplate.Domain.HeroEquipment;

/// <summary>
///     Which of their equipment sets heroes wear in each kind of encounter.
/// </summary>
public sealed class HeroEquipmentRoutes : IHeroEquipmentRouteRegistry, IHeroEquipmentRouter
{
    private readonly Dictionary<EncounterType, IReadOnlyList<HeroEquipmentSlot>> _slotsByEncounterType = new();

    public void Route(EncounterType encounterType, IReadOnlyList<HeroEquipmentSlot> slots)
    {
        _slotsByEncounterType[encounterType] = slots.ToList();
    }

    public HeroEquipmentSlot? ChooseSlot(EncounterType encounterType,
        IReadOnlyCollection<HeroEquipmentSlot> filledSlots)
    {
        if (!_slotsByEncounterType.TryGetValue(encounterType, out IReadOnlyList<HeroEquipmentSlot> slots))
        {
            return null;
        }

        foreach (HeroEquipmentSlot slot in slots)
        {
            if (filledSlots.Contains(slot))
            {
                return slot;
            }
        }

        return null;
    }

    public bool HoldsBattleGear(HeroEquipmentSlot slot)
    {
        if (slot == HeroEquipmentSlot.Battle)
        {
            return true;
        }

        return _slotsByEncounterType
            .Where(route => IsFight(route.Key))
            .Any(route => route.Value.Contains(slot));
    }

    private static bool IsFight(EncounterType encounterType) =>
        encounterType == EncounterType.Battle || encounterType == EncounterType.Siege;
}
