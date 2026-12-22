using System.Linq;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using Equipment = TaleWorlds.Core.Equipment;

namespace Bannerlord.ExpandedTemplate.Integration.HeroOutfits;

/// <summary>
///     Reads a hero's three equipment sets and builds the equipment an outfit plan describes.
/// </summary>
public sealed class HeroEquipmentSets
{
    private static readonly EquipmentIndex[] WeaponSlots =
    {
        EquipmentIndex.Weapon0, EquipmentIndex.Weapon1, EquipmentIndex.Weapon2, EquipmentIndex.Weapon3
    };

    private static readonly EquipmentIndex[] ArmourSlots =
    {
        EquipmentIndex.Head, EquipmentIndex.Body, EquipmentIndex.Leg, EquipmentIndex.Gloves, EquipmentIndex.Cape
    };

    private static readonly EquipmentIndex[] OtherSlots =
    {
        EquipmentIndex.ExtraWeaponSlot, EquipmentIndex.Horse, EquipmentIndex.HorseHarness
    };

    public OutfitContents ReadContents(Hero hero, HeroOutfit outfit)
    {
        Equipment equipment = Get(hero, outfit);

        return new OutfitContents(
            HasAnyItem(equipment, WeaponSlots),
            HasAnyItem(equipment, ArmourSlots),
            HasAnyItem(equipment, OtherSlots));
    }

    /// <summary>
    ///     A new set holding the items <paramref name="plan" /> picks from the hero's outfits. A copy keeps mission
    ///     changes, such as spent ammunition, off the hero.
    /// </summary>
    public Equipment Compose(Hero hero, OutfitPlan plan, Equipment.EquipmentType equipmentType)
    {
        var composed = new Equipment(equipmentType);

        CopySlots(Get(hero, plan.WeaponsFrom), composed, WeaponSlots);
        CopySlots(Get(hero, plan.ArmourFrom), composed, ArmourSlots);
        CopySlots(Get(hero, plan.OtherSlotsFrom), composed, OtherSlots);

        return composed;
    }

    /// <summary>
    ///     The set type mission code expects for <paramref name="missionType" />. Native stealth missions read stealth
    ///     sets, everything else reads battle sets.
    /// </summary>
    public Equipment.EquipmentType EquipmentTypeFor(MissionType? missionType) => missionType switch
    {
        MissionType.HideoutAttack or MissionType.SettlementStealth or null => Equipment.EquipmentType.Stealth,
        _ => Equipment.EquipmentType.Battle
    };

    public bool IsOwnStealthOutfit(Hero hero, Equipment equipment) => ReferenceEquals(equipment, hero.StealthEquipment);

    private static bool HasAnyItem(Equipment equipment, EquipmentIndex[] slots) =>
        slots.Any(slot => !equipment[slot].IsEmpty);

    private static void CopySlots(Equipment source, Equipment target, EquipmentIndex[] slots)
    {
        foreach (EquipmentIndex slot in slots)
        {
            target[slot] = source[slot];
        }
    }

    private static Equipment Get(Hero hero, HeroOutfit outfit) => outfit switch
    {
        HeroOutfit.Civilian => hero.CivilianEquipment,
        HeroOutfit.Stealth => hero.StealthEquipment,
        _ => hero.BattleEquipment
    };
}
