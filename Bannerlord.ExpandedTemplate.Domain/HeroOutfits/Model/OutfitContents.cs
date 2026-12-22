namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

/// <summary>
///     What an outfit holds, as far as the outfit rules need to know.
/// </summary>
public readonly struct OutfitContents
{
    public OutfitContents(bool hasWeapons, bool hasArmour, bool hasOtherItems)
    {
        HasWeapons = hasWeapons;
        HasArmour = hasArmour;
        HasOtherItems = hasOtherItems;
    }

    /// <summary>
    ///     Whether any of the four weapon slots holds an item.
    /// </summary>
    public bool HasWeapons { get; }

    /// <summary>
    ///     Whether any of the head, body, leg, gloves or cape slots holds an item.
    /// </summary>
    public bool HasArmour { get; }

    /// <summary>
    ///     Whether the banner, horse or harness slot holds an item.
    /// </summary>
    public bool HasOtherItems { get; }

    public bool IsEmpty => !HasWeapons && !HasArmour && !HasOtherItems;
}
