using Bannerlord.ExpandedTemplate.Domain.HeroOutfits;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;
using NUnit.Framework;

namespace Bannerlord.ExpandedTemplate.Domain.Tests.HeroOutfits;

public class MissionTypeRuleShould
{
    private readonly MissionTypeRule _missionTypeRule = new();

    [Test]
    public void ClassifyAFightOutsideASettlementAsAFieldBattle()
    {
        Assert.That(_missionTypeRule.Classify(Facts()), Is.EqualTo(MissionType.FieldBattle));
    }

    [Test]
    public void ClassifyASiegeAssault()
    {
        Assert.That(_missionTypeRule.Classify(Facts(isSiegeBattle: true)), Is.EqualTo(MissionType.Siege));
    }

    [Test]
    public void ClassifyTheBesiegedSideOfASallyOut()
    {
        MissionType? missionType = _missionTypeRule.Classify(Facts(isSallyOut: true, isHeroOnBesiegedSide: true));

        Assert.That(missionType, Is.EqualTo(MissionType.SallyOutBesieged));
    }

    [Test]
    public void ClassifyTheBesiegersOfASallyOut()
    {
        MissionType? missionType = _missionTypeRule.Classify(Facts(isSallyOut: true, isHeroOnBesiegedSide: false));

        Assert.That(missionType, Is.EqualTo(MissionType.SallyOutBesiegers));
    }

    [Test]
    public void ClassifyARelievingArmyBySideEvenThoughNativeCallsItASiegeBattle()
    {
        MissionType? missionType =
            _missionTypeRule.Classify(Facts(isSallyOut: true, isHeroOnBesiegedSide: true, isSiegeBattle: true));

        Assert.That(missionType, Is.EqualTo(MissionType.SallyOutBesieged));
    }

    [Test]
    public void ClassifyAHideoutAttackThatRunsInStealthMode()
    {
        MissionType? missionType = _missionTypeRule.Classify(Facts(isHideout: true, isStealthMode: true));

        Assert.That(missionType, Is.EqualTo(MissionType.HideoutAttack));
    }

    [Test]
    public void ClassifyAStealthMissionInASettlement()
    {
        MissionType? missionType = _missionTypeRule.Classify(Facts(isStealthMode: true, isFriendly: true));

        Assert.That(missionType, Is.EqualTo(MissionType.SettlementStealth));
    }

    [Test]
    public void ClassifyWalkingASettlementInDisguiseAsSettlementStealth()
    {
        MissionType? missionType = _missionTypeRule.Classify(Facts(isPlayerDisguised: true, isFriendly: true));

        Assert.That(missionType, Is.EqualTo(MissionType.SettlementStealth));
    }

    [Test]
    public void GiveNoMissionTypeToAPeacefulVisit()
    {
        Assert.That(_missionTypeRule.Classify(Facts(isFriendly: true)), Is.Null);
    }

    private static MissionFacts Facts(bool isSallyOut = false, bool isHeroOnBesiegedSide = false,
        bool isSiegeBattle = false, bool isHideout = false, bool isStealthMode = false, bool isPlayerDisguised = false,
        bool isFriendly = false) =>
        new(isSallyOut, isHeroOnBesiegedSide, isSiegeBattle, isHideout, isStealthMode, isPlayerDisguised, isFriendly);
}
