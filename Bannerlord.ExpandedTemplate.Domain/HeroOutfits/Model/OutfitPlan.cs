namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

/// <summary>
///     Which outfit each group of slots is copied from when dressing a hero.
/// </summary>
public readonly struct OutfitPlan
{
    /// <summary>
    ///     A plan that copies every slot from <paramref name="outfit" />.
    /// </summary>
    public OutfitPlan(HeroOutfit outfit) : this(outfit, outfit, outfit)
    {
    }

    public OutfitPlan(HeroOutfit weaponsFrom, HeroOutfit armourFrom, HeroOutfit otherSlotsFrom)
    {
        WeaponsFrom = weaponsFrom;
        ArmourFrom = armourFrom;
        OtherSlotsFrom = otherSlotsFrom;
    }

    /// <summary>
    ///     The source of the four weapon slots.
    /// </summary>
    public HeroOutfit WeaponsFrom { get; }

    /// <summary>
    ///     The source of the head, body, leg, gloves and cape slots.
    /// </summary>
    public HeroOutfit ArmourFrom { get; }

    /// <summary>
    ///     The source of the banner, horse and harness slots.
    /// </summary>
    public HeroOutfit OtherSlotsFrom { get; }

    public bool IsWhole(HeroOutfit outfit) =>
        WeaponsFrom == outfit && ArmourFrom == outfit && OtherSlotsFrom == outfit;
}
