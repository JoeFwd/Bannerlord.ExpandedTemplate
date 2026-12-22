using Bannerlord.ExpandedTemplate.Domain.HeroOutfits;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;
using NUnit.Framework;

namespace Bannerlord.ExpandedTemplate.Domain.Tests.HeroOutfits;

public class HeroOutfitRoutesShould
{
    private HeroOutfitRoutes _heroOutfitRoutes = null!;

    // NUnit reuses one instance of the fixture for every test, so each test gets fresh routes here.
    [SetUp]
    public void CreateRoutes()
    {
        _heroOutfitRoutes = new HeroOutfitRoutes();
    }

    [Test]
    public void FindNoRouteForAMissionTypeWithoutOne()
    {
        Assert.That(_heroOutfitRoutes.Find(MissionType.Siege), Is.Null);
    }

    [Test]
    public void FindTheRouteGivenForAMissionType()
    {
        _heroOutfitRoutes.Route(MissionType.Siege, new HeroOutfitRoute(HeroOutfit.Stealth, HeroOutfit.Battle));

        HeroOutfitRoute? route = _heroOutfitRoutes.Find(MissionType.Siege);

        Assert.That(route?.Outfit, Is.EqualTo(HeroOutfit.Stealth));
        Assert.That(route?.FillEmptyGroupsFrom, Is.EqualTo(HeroOutfit.Battle));
    }

    [Test]
    public void ReplaceAnEarlierRouteForTheSameMissionType()
    {
        _heroOutfitRoutes.Route(MissionType.SettlementStealth, new HeroOutfitRoute(HeroOutfit.Battle));
        _heroOutfitRoutes.Route(MissionType.SettlementStealth, new HeroOutfitRoute(HeroOutfit.Civilian));

        Assert.That(_heroOutfitRoutes.Find(MissionType.SettlementStealth)?.Outfit, Is.EqualTo(HeroOutfit.Civilian));
    }

    [Test]
    public void FindAFightingRouteThatUsesTheOutfit()
    {
        _heroOutfitRoutes.Route(MissionType.HideoutAttack, new HeroOutfitRoute(HeroOutfit.Stealth, HeroOutfit.Battle));

        Assert.That(_heroOutfitRoutes.FindFightingRoute(HeroOutfit.Stealth)?.Outfit, Is.EqualTo(HeroOutfit.Stealth));
    }

    [Test]
    public void NotCountSettlementStealthAsAFight()
    {
        _heroOutfitRoutes.Route(MissionType.SettlementStealth, new HeroOutfitRoute(HeroOutfit.Stealth));

        Assert.That(_heroOutfitRoutes.FindFightingRoute(HeroOutfit.Stealth), Is.Null);
    }

    [Test]
    public void FindNoFightingRouteForAnOutfitNoFightUses()
    {
        _heroOutfitRoutes.Route(MissionType.Siege, new HeroOutfitRoute(HeroOutfit.Stealth, HeroOutfit.Battle));

        Assert.That(_heroOutfitRoutes.FindFightingRoute(HeroOutfit.Civilian), Is.Null);
    }

    [Test]
    public void PreferTheFirstFightingMissionTypeWhenSeveralUseTheOutfit()
    {
        _heroOutfitRoutes.Route(MissionType.HideoutAttack, new HeroOutfitRoute(HeroOutfit.Stealth));
        _heroOutfitRoutes.Route(MissionType.Siege, new HeroOutfitRoute(HeroOutfit.Stealth, HeroOutfit.Battle));

        Assert.That(_heroOutfitRoutes.FindFightingRoute(HeroOutfit.Stealth)?.FillEmptyGroupsFrom,
            Is.EqualTo(HeroOutfit.Battle));
    }
}
