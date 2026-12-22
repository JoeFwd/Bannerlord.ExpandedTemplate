namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

/// <summary>
///     The outfit heroes wear in one kind of mission. With <see cref="FillEmptyGroupsFrom" />, an empty weapon or
///     armour group of <see cref="Outfit" /> is taken whole from that other outfit.
/// </summary>
public readonly struct HeroOutfitRoute
{
    public HeroOutfitRoute(HeroOutfit outfit, HeroOutfit? fillEmptyGroupsFrom = null)
    {
        Outfit = outfit;
        FillEmptyGroupsFrom = fillEmptyGroupsFrom;
    }

    public HeroOutfit Outfit { get; }

    public HeroOutfit? FillEmptyGroupsFrom { get; }
}
