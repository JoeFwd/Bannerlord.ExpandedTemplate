using Bannerlord.ExpandedTemplate.Domain.HeroOutfits.Model;

namespace Bannerlord.ExpandedTemplate.Domain.HeroOutfits;

public interface IHeroOutfitRouteRegistry
{
    /// <summary>
    ///     Makes player clan heroes wear <paramref name="route" /> in <paramref name="missionType" /> missions instead
    ///     of what the game picks. Replaces any earlier route for that mission type.
    /// </summary>
    void Route(MissionType missionType, HeroOutfitRoute route);
}
