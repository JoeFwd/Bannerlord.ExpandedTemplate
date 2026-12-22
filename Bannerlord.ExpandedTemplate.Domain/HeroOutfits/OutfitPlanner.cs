using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits;

/// <summary>
///     Decides which outfit each group of a hero's slots is copied from.
/// </summary>
public sealed class OutfitPlanner
{
    /// <summary>
    ///     Plans the outfit of <paramref name="route" />, given what its outfit holds. A hero is never left in an
    ///     empty outfit: without a group fallback, an empty outfit becomes the battle outfit.
    /// </summary>
    public OutfitPlan Plan(HeroOutfitRoute route, OutfitContents contents)
    {
        if (route.FillEmptyGroupsFrom is { } fallback)
        {
            return new OutfitPlan(
                contents.HasWeapons ? route.Outfit : fallback,
                contents.HasArmour ? route.Outfit : fallback,
                fallback);
        }

        return contents.IsEmpty ? new OutfitPlan(HeroOutfit.Battle) : new OutfitPlan(route.Outfit);
    }
}
