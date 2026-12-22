using Bannerlord.ExpandedTemplate.Domain.HeroOutfits;
using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;
using TaleWorlds.CampaignSystem;
using Equipment = TaleWorlds.Core.Equipment;

namespace Bannerlord.ExpandedTemplate.Integration.HeroOutfits;

/// <summary>
///     Builds the equipment a hero would fight in when a route makes them fight in one of their outfits, so that UI
///     code can show it.
/// </summary>
public sealed class FightingOutfitComposer
{
    private readonly IFightingOutfitFinder _fightingOutfitFinder;
    private readonly OutfitPlanner _outfitPlanner;
    private readonly HeroEquipmentSets _heroEquipmentSets;

    public FightingOutfitComposer(IFightingOutfitFinder fightingOutfitFinder, OutfitPlanner outfitPlanner,
        HeroEquipmentSets heroEquipmentSets)
    {
        _fightingOutfitFinder = fightingOutfitFinder;
        _outfitPlanner = outfitPlanner;
        _heroEquipmentSets = heroEquipmentSets;
    }

    /// <summary>
    ///     The equipment <paramref name="hero" /> fights in when wearing <paramref name="outfit" />, or null when no
    ///     route makes heroes fight in it.
    /// </summary>
    public Equipment? Compose(Hero hero, HeroOutfit outfit)
    {
        HeroOutfitRoute? route = _fightingOutfitFinder.FindFightingRoute(outfit);

        if (route == null)
        {
            return null;
        }

        OutfitPlan plan = _outfitPlanner.Plan(route.Value, _heroEquipmentSets.ReadContents(hero, outfit));

        return _heroEquipmentSets.Compose(hero, plan, Equipment.EquipmentType.Battle);
    }
}
