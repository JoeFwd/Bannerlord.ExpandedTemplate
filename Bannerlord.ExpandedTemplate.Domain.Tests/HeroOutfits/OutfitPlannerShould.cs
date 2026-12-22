using Bannerlord.ExpandedTemplate.Domain.HeroOutfits;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;
using NUnit.Framework;

namespace Bannerlord.ExpandedTemplate.Domain.Tests.HeroOutfits;

public class OutfitPlannerShould
{
    private static readonly OutfitContents Empty = new(false, false, false);
    private static readonly OutfitContents WeaponsOnly = new(true, false, false);
    private static readonly OutfitContents ArmourOnly = new(false, true, false);
    private static readonly OutfitContents WeaponsAndArmour = new(true, true, false);
    private static readonly OutfitContents BannerOnly = new(false, false, true);

    private readonly OutfitPlanner _outfitPlanner = new();

    [Test]
    public void WearTheOutfitAsItIsWithoutAGroupFallback()
    {
        OutfitPlan plan = _outfitPlanner.Plan(new HeroOutfitRoute(HeroOutfit.Civilian), ArmourOnly);

        Assert.That(plan.IsWhole(HeroOutfit.Civilian), Is.True);
    }

    [Test]
    public void WearTheBattleOutfitWhenTheOutfitIsEmptyWithoutAGroupFallback()
    {
        OutfitPlan plan = _outfitPlanner.Plan(new HeroOutfitRoute(HeroOutfit.Stealth), Empty);

        Assert.That(plan.IsWhole(HeroOutfit.Battle), Is.True);
    }

    [Test]
    public void KeepAnOutfitThatOnlyHoldsABannerWithoutAGroupFallback()
    {
        OutfitPlan plan = _outfitPlanner.Plan(new HeroOutfitRoute(HeroOutfit.Stealth), BannerOnly);

        Assert.That(plan.IsWhole(HeroOutfit.Stealth), Is.True);
    }

    [Test]
    public void TakeBothGroupsFromTheOutfitWhenItHasWeaponsAndArmour()
    {
        OutfitPlan plan = _outfitPlanner.Plan(Siege(), WeaponsAndArmour);

        Assert.That(plan.WeaponsFrom, Is.EqualTo(HeroOutfit.Stealth));
        Assert.That(plan.ArmourFrom, Is.EqualTo(HeroOutfit.Stealth));
    }

    [Test]
    public void TakeTheArmourFromTheFallbackWhenTheOutfitHasOnlyWeapons()
    {
        OutfitPlan plan = _outfitPlanner.Plan(Siege(), WeaponsOnly);

        Assert.That(plan.WeaponsFrom, Is.EqualTo(HeroOutfit.Stealth));
        Assert.That(plan.ArmourFrom, Is.EqualTo(HeroOutfit.Battle));
    }

    [Test]
    public void TakeTheWeaponsFromTheFallbackWhenTheOutfitHasOnlyArmour()
    {
        OutfitPlan plan = _outfitPlanner.Plan(Siege(), ArmourOnly);

        Assert.That(plan.WeaponsFrom, Is.EqualTo(HeroOutfit.Battle));
        Assert.That(plan.ArmourFrom, Is.EqualTo(HeroOutfit.Stealth));
    }

    [Test]
    public void TakeEverythingFromTheFallbackWhenTheOutfitIsEmpty()
    {
        OutfitPlan plan = _outfitPlanner.Plan(Siege(), Empty);

        Assert.That(plan.IsWhole(HeroOutfit.Battle), Is.True);
    }

    [Test]
    public void AlwaysTakeTheBannerHorseAndHarnessFromTheFallback()
    {
        OutfitPlan plan = _outfitPlanner.Plan(Siege(), new OutfitContents(true, true, true));

        Assert.That(plan.OtherSlotsFrom, Is.EqualTo(HeroOutfit.Battle));
    }

    private static HeroOutfitRoute Siege() => new(HeroOutfit.Stealth, HeroOutfit.Battle);
}
