using Bannerlord.ExpandedTemplate.Integration.HeroOutfits;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace Bannerlord.ExpandedTemplate.API.HeroOutfits;

/// <summary>
///     Tells UI code what a hero fights in, so that an inventory can show the outfit the routes will put together.
/// </summary>
public sealed class HeroOutfitPreview
{
    private readonly FightingOutfitComposer _fightingOutfitComposer;
    private readonly HeroOutfitRouteMapper _heroOutfitRouteMapper;

    public HeroOutfitPreview(FightingOutfitComposer fightingOutfitComposer, HeroOutfitRouteMapper heroOutfitRouteMapper)
    {
        _fightingOutfitComposer = fightingOutfitComposer;
        _heroOutfitRouteMapper = heroOutfitRouteMapper;
    }

    /// <summary>
    ///     A new set holding what <paramref name="hero" /> fights in when a route makes heroes fight in
    ///     <paramref name="outfit" />, with empty groups already filled. Null when no route makes heroes fight in it.
    /// </summary>
    public Equipment? FindFightingOutfit(Hero hero, Outfit outfit) =>
        _fightingOutfitComposer.Compose(hero, _heroOutfitRouteMapper.Map(outfit));
}
