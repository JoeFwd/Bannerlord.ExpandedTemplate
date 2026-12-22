using System.Collections.Generic;
using Bannerlord.ExpandedTemplate.API.HeroOutfits;
using Bannerlord.ExpandedTemplate.API.Logging;
using Bannerlord.ExpandedTemplate.Integration;

namespace Bannerlord.ExpandedTemplate.API;

public class BannerlordExpandedTemplateApi
{
    private readonly HeroOutfitRouteMapper _heroOutfitRouteMapper = new();
    private readonly List<(MissionType MissionType, Outfit Outfit, Outfit? FillEmptyGroupsFrom)> _heroOutfits = new();
    private ExpandedTemplateSubModule? _expandedTemplateSubModule;

    public BannerlordExpandedTemplateApi UseLoggerFactory(ILoggerFactory loggerFactory)
    {
        _expandedTemplateSubModule = new ExpandedTemplateSubModule(new LoggerFactoryAdapter(loggerFactory));
        return this;
    }

    /// <summary>
    ///     Makes the player and their clan's heroes wear <paramref name="outfit" /> in <paramref name="missionType" />
    ///     missions instead of what the game picks, e.g. their stealth set in sieges.
    ///     <para>
    ///         With <paramref name="fillEmptyGroupsFrom" />, the weapons of <paramref name="outfit" /> are used only if it
    ///         holds a weapon, else all weapons of <paramref name="fillEmptyGroupsFrom" />. Armour works the same way.
    ///         The banner, horse and harness always come from <paramref name="fillEmptyGroupsFrom" />.
    ///     </para>
    ///     <para>
    ///         A hero is never left in an empty set: without <paramref name="fillEmptyGroupsFrom" />, an empty
    ///         <paramref name="outfit" /> becomes the battle set. When the game itself dresses a hero in an empty stealth
    ///         set, the hero wears the battle set too.
    ///     </para>
    /// </summary>
    public BannerlordExpandedTemplateApi UseHeroOutfit(MissionType missionType, Outfit outfit,
        Outfit? fillEmptyGroupsFrom = null)
    {
        _heroOutfits.Add((missionType, outfit, fillEmptyGroupsFrom));
        return this;
    }

    public void Bind()
    {
        ExpandedTemplateSubModule expandedTemplateSubModule = GetExpandedTemplateSubModule();

        foreach ((MissionType missionType, Outfit outfit, Outfit? fillEmptyGroupsFrom) in _heroOutfits)
        {
            expandedTemplateSubModule.UseHeroOutfit(
                _heroOutfitRouteMapper.Map(missionType),
                _heroOutfitRouteMapper.Map(outfit, fillEmptyGroupsFrom));
        }

        expandedTemplateSubModule.Inject();
    }

    /// <summary>
    ///     A preview of the outfits heroes fight in, for UI code. It follows every route given to this API. Call it after
    ///     <see cref="UseLoggerFactory" />.
    /// </summary>
    public HeroOutfitPreview CreateHeroOutfitPreview() =>
        new(GetExpandedTemplateSubModule().CreateFightingOutfitComposer(), _heroOutfitRouteMapper);

    private ExpandedTemplateSubModule GetExpandedTemplateSubModule() =>
        _expandedTemplateSubModule ??= new ExpandedTemplateSubModule();
}
