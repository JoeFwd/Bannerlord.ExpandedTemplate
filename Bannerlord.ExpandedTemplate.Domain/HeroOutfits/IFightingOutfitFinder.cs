using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits;

public interface IFightingOutfitFinder
{
    /// <summary>
    ///     A route that makes heroes fight in <paramref name="outfit" />, or null when none does. When several do, the
    ///     one for the first fighting mission type wins.
    /// </summary>
    HeroOutfitRoute? FindFightingRoute(HeroOutfit outfit);
}
