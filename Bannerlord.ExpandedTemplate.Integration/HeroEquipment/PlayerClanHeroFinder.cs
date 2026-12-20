using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace Bannerlord.ExpandedTemplate.Integration.HeroEquipment;

/// <summary>
///     Finds the heroes whose equipment the player picks, so the mod never overrides it from rosters.
/// </summary>
public sealed class PlayerClanHeroFinder
{
    public Hero? Find(BasicCharacterObject? character)
    {
        if (character is not CharacterObject { IsHero: true } characterObject)
        {
            return null;
        }

        Hero? hero = characterObject.HeroObject;

        return hero != null && Clan.PlayerClan != null && hero.Clan == Clan.PlayerClan ? hero : null;
    }
}
