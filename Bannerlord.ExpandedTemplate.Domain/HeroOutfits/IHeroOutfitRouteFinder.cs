using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits;

public interface IHeroOutfitRouteFinder
{
    /// <summary>
    ///     The route for <paramref name="missionType" />, or null when the game's own choice stands.
    /// </summary>
    HeroOutfitRoute? Find(MissionType missionType);
}
