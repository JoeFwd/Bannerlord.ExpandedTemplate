using Bannerlord.ExpandedTemplate.Domain.EquipmentPool.Model;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment;
using Bannerlord.ExpandedTemplate.Domain.HeroEquipment.Model;
using NUnit.Framework;

namespace Bannerlord.ExpandedTemplate.Domain.Tests.HeroEquipment;

public class HeroEquipmentRoutesShould
{
    private static readonly HeroEquipmentSlot[] AllSlots =
        { HeroEquipmentSlot.Battle, HeroEquipmentSlot.Civilian, HeroEquipmentSlot.Stealth };

    [Test]
    public void ChooseNoSlotWithoutARouteForTheEncounter()
    {
        var routes = new HeroEquipmentRoutes();
        routes.Route(EncounterType.Siege, new[] { HeroEquipmentSlot.Stealth });

        HeroEquipmentSlot? slot = routes.ChooseSlot(EncounterType.Stealth, AllSlots);

        Assert.That(slot, Is.Null);
    }

    [Test]
    public void ChooseTheFirstRoutedSlot()
    {
        var routes = new HeroEquipmentRoutes();
        routes.Route(EncounterType.Siege, new[] { HeroEquipmentSlot.Stealth, HeroEquipmentSlot.Battle });

        HeroEquipmentSlot? slot = routes.ChooseSlot(EncounterType.Siege, AllSlots);

        Assert.That(slot, Is.EqualTo(HeroEquipmentSlot.Stealth));
    }

    [Test]
    public void SkipEmptySlots()
    {
        var routes = new HeroEquipmentRoutes();
        routes.Route(EncounterType.Siege, new[] { HeroEquipmentSlot.Stealth, HeroEquipmentSlot.Battle });

        HeroEquipmentSlot? slot = routes.ChooseSlot(EncounterType.Siege,
            new[] { HeroEquipmentSlot.Battle, HeroEquipmentSlot.Civilian });

        Assert.That(slot, Is.EqualTo(HeroEquipmentSlot.Battle));
    }

    [Test]
    public void ChooseNoSlotWhenEveryRoutedSlotIsEmpty()
    {
        var routes = new HeroEquipmentRoutes();
        routes.Route(EncounterType.Stealth, new[] { HeroEquipmentSlot.Civilian });

        HeroEquipmentSlot? slot = routes.ChooseSlot(EncounterType.Stealth, new[] { HeroEquipmentSlot.Battle });

        Assert.That(slot, Is.Null);
    }

    [Test]
    public void ReplaceAnEarlierRouteForTheSameEncounter()
    {
        var routes = new HeroEquipmentRoutes();
        routes.Route(EncounterType.Stealth, new[] { HeroEquipmentSlot.Battle });
        routes.Route(EncounterType.Stealth, new[] { HeroEquipmentSlot.Civilian });

        HeroEquipmentSlot? slot = routes.ChooseSlot(EncounterType.Stealth, AllSlots);

        Assert.That(slot, Is.EqualTo(HeroEquipmentSlot.Civilian));
    }

    [Test]
    public void KeepTheRouteWhenTheCallerChangesItsList()
    {
        var routes = new HeroEquipmentRoutes();
        var slots = new List<HeroEquipmentSlot> { HeroEquipmentSlot.Stealth };
        routes.Route(EncounterType.Siege, slots);

        slots[0] = HeroEquipmentSlot.Civilian;

        Assert.That(routes.ChooseSlot(EncounterType.Siege, AllSlots), Is.EqualTo(HeroEquipmentSlot.Stealth));
    }

    [Test]
    public void HoldBattleGearInTheStealthSlotWhenSiegesUseIt()
    {
        var routes = new HeroEquipmentRoutes();
        routes.Route(EncounterType.Siege, new[] { HeroEquipmentSlot.Stealth, HeroEquipmentSlot.Battle });

        Assert.That(routes.HoldsBattleGear(HeroEquipmentSlot.Stealth), Is.True);
    }

    [Test]
    public void NotHoldBattleGearInASlotOnlyNonFightsUse()
    {
        var routes = new HeroEquipmentRoutes();
        routes.Route(EncounterType.Stealth, new[] { HeroEquipmentSlot.Civilian });

        Assert.That(routes.HoldsBattleGear(HeroEquipmentSlot.Civilian), Is.False);
        Assert.That(routes.HoldsBattleGear(HeroEquipmentSlot.Stealth), Is.False);
    }

    [Test]
    public void AlwaysHoldBattleGearInTheBattleSlot()
    {
        var routes = new HeroEquipmentRoutes();

        Assert.That(routes.HoldsBattleGear(HeroEquipmentSlot.Battle), Is.True);
    }
}
