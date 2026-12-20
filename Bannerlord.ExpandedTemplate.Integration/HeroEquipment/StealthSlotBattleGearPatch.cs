using System.Reflection;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;
using Harmony.DependencyInjection.Patches;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;

namespace Bannerlord.ExpandedTemplate.Integration.HeroEquipment;

/// <summary>
///     Lets the inventory put battle items into the stealth outfit when a route makes heroes fight in it. The
///     inventory only accepts items flagged as stealth there, and reads the flag from SPItemVM.IsStealthItem.
/// </summary>
public class StealthSlotBattleGearPatch : IPatch
{
    private static IHeroEquipmentRouter _heroEquipmentRouter = null!;

    public StealthSlotBattleGearPatch(IHeroEquipmentRouter heroEquipmentRouter)
    {
        _heroEquipmentRouter = heroEquipmentRouter;
    }

    // The SPItemVM constructor sets IsStealthItem and then calls UpdateHintTexts. The patch library only targets
    // methods, not constructors, and the property getter is small enough to be inlined into its callers.
    public MethodInfo? TargetMethod =>
        typeof(SPItemVM).GetMethod(nameof(SPItemVM.UpdateHintTexts), BindingFlags.Public | BindingFlags.Instance);

    public MethodInfo? PatchMethod =>
        typeof(StealthSlotBattleGearPatch).GetMethod(nameof(Postfix), BindingFlags.Public | BindingFlags.Static);

    public PatchType PatchType => PatchType.Postfix;

    public static void Postfix(SPItemVM __instance)
    {
        ItemObject? item = __instance.ItemRosterElement.EquipmentElement.Item;

        if (item == null || __instance.IsStealthItem || !__instance.IsEquipableItem)
        {
            return;
        }

        // The stealth outfit has no mount or harness slot.
        if (item.HasHorseComponent || item.Type == ItemObject.ItemTypeEnum.HorseHarness)
        {
            return;
        }

        if (_heroEquipmentRouter.HoldsBattleGear(HeroEquipmentSlot.Stealth))
        {
            __instance.IsStealthItem = true;
        }
    }
}
