using System;
using System.Linq;
using Bannerlord.ExpandedTemplate.API.HeroOutfits;
using NUnit.Framework;
using DomainHeroOutfit = Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model.HeroOutfit;
using DomainMissionType = Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model.MissionType;

namespace Bannerlord.ExpandedTemplate.Integration.Tests.HeroOutfits;

public class HeroOutfitRouteMapperShould
{
    private readonly HeroOutfitRouteMapper _heroOutfitRouteMapper = new();

    [Test]
    public void MapEveryMissionTypeToTheDomainValueOfTheSameName()
    {
        foreach (MissionType missionType in Enum.GetValues(typeof(MissionType)).Cast<MissionType>())
        {
            Assert.That(_heroOutfitRouteMapper.Map(missionType).ToString(), Is.EqualTo(missionType.ToString()));
        }
    }

    [Test]
    public void MapEveryOutfitToTheDomainValueOfTheSameName()
    {
        foreach (Outfit outfit in Enum.GetValues(typeof(Outfit)).Cast<Outfit>())
        {
            Assert.That(_heroOutfitRouteMapper.Map(outfit).ToString(), Is.EqualTo(outfit.ToString()));
        }
    }

    [Test]
    public void CoverEveryDomainMissionType()
    {
        Assert.That(Enum.GetValues(typeof(MissionType)).Length,
            Is.EqualTo(Enum.GetValues(typeof(DomainMissionType)).Length));
    }

    [Test]
    public void MapARouteWithItsGroupFallback()
    {
        var route = _heroOutfitRouteMapper.Map(Outfit.Stealth, Outfit.Battle);

        Assert.That(route.Outfit, Is.EqualTo(DomainHeroOutfit.Stealth));
        Assert.That(route.FillEmptyGroupsFrom, Is.EqualTo(DomainHeroOutfit.Battle));
    }

    [Test]
    public void MapARouteWithoutAGroupFallback()
    {
        var route = _heroOutfitRouteMapper.Map(Outfit.Civilian, null);

        Assert.That(route.FillEmptyGroupsFrom, Is.Null);
    }
}
