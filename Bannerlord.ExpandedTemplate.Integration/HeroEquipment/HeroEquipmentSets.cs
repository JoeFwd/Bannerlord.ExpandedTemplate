using System.Collections.Generic;
using System.Linq;
using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Model;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using Equipment = TaleWorlds.Core.Equipment;

namespace Bannerlord.ExpandedTemplate.Integration.HeroEquipment;

/// <summary>
///     Reads a hero's three equipment sets for the routes.
/// </summary>
public sealed class HeroEquipmentSets
{
    private static readonly HeroEquipmentSlot[] AllSlots =
        { HeroEquipmentSlot.Battle, HeroEquipmentSlot.Civilian, HeroEquipmentSlot.Stealth };

    public IReadOnlyCollection<HeroEquipmentSlot> FindFilled(Hero hero) =>
        AllSlots.Where(slot => !Get(hero, slot).IsEmpty()).ToList();

    /// <summary>
    ///     A copy of the hero's <paramref name="slot" /> set, typed for <paramref name="encounterType" /> so that
    ///     mission code reading the type sees what it expects. A copy keeps mission changes off the hero.
    /// </summary>
    public Equipment CopyFor(Hero hero, HeroEquipmentSlot slot, EncounterType encounterType)
    {
        var copy = new Equipment(ToEquipmentType(encounterType));
        copy.FillFrom(Get(hero, slot), false);

        return copy;
    }

    private static Equipment Get(Hero hero, HeroEquipmentSlot slot) => slot switch
    {
        HeroEquipmentSlot.Civilian => hero.CivilianEquipment,
        HeroEquipmentSlot.Stealth => hero.StealthEquipment,
        _ => hero.BattleEquipment
    };

    private static Equipment.EquipmentType ToEquipmentType(EncounterType encounterType) => encounterType switch
    {
        EncounterType.Civilian => Equipment.EquipmentType.Civilian,
        EncounterType.Stealth => Equipment.EquipmentType.Stealth,
        _ => Equipment.EquipmentType.Battle
    };
}
