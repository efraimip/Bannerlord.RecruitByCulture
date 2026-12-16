using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace RecruitByCulture
{
    public class SubModule : MBSubModuleBase
    {
        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);

            if (game.GameType is Campaign && gameStarterObject is CampaignGameStarter campaignStarter)
            {
                campaignStarter.AddModel(new CultureVolunteerModel());
            }
        }
    }

    public class CultureVolunteerModel : DefaultVolunteerModel
    {
        public override int MaximumIndexHeroCanRecruitFromHero(Hero buyerHero, Hero sellerHero, int useValueAsRelation = -101)
        {
            // Only apply custom restrictions to the player
            if (buyerHero != Hero.MainHero)
            {
                return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
            }

            Settlement settlement = sellerHero?.CurrentSettlement;
            if (settlement == null)
            {
                return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
            }

            // Read live MCM settings (falls back to defaults if MCM is not installed)
            int minReputation = MCMSettings.Instance?.RequiredReputation ?? 50;
            bool allowForeignInKingdom = MCMSettings.Instance?.AllowForeignCultureInKingdomFiefs ?? true;

            IFaction buyerFaction = buyerHero.MapFaction;
            IFaction settlementFaction = settlement.MapFaction;
            CultureObject settlementCulture = settlement.Culture;

            // 1. Always allow recruiting from fiefs personally owned by the player's clan
            if (settlement.OwnerClan == Clan.PlayerClan)
            {
                return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
            }

            // 2. Allow if the settlement matches the player's personal culture OR the player's kingdom/mercenary culture
            if (settlementCulture != null)
            {
                bool matchesPlayerCulture = buyerHero.Culture == settlementCulture;
                bool matchesFactionCulture = buyerFaction != null && buyerFaction.Culture == settlementCulture;

                if (matchesPlayerCulture || matchesFactionCulture)
                {
                    return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
                }
            }

            // 3. If the fief belongs to the player's kingdom (owned by another vassal) AND the MCM toggle is ON, allow it
            bool isSameKingdom = buyerFaction != null && buyerFaction == settlementFaction;
            if (isSameKingdom && allowForeignInKingdom)
            {
                return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
            }

            // 4. Reputation Check A: Fief owner (works for both foreign lords AND same-kingdom vassals when toggle is OFF)
            Hero fiefOwner = settlement.OwnerClan?.Leader;
            if (fiefOwner != null && buyerHero.GetRelation(fiefOwner) >= minReputation)
            {
                return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
            }

            // 5. Reputation Check B: Ruler of the fief's owning kingdom OR the king representing the fief's native culture
            Hero settlementKingdomRuler = settlementFaction?.Leader;
            if (!isSameKingdom && settlementKingdomRuler != null && buyerHero.GetRelation(settlementKingdomRuler) >= minReputation)
            {
                return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
            }

            if (settlementCulture != null)
            {
                Kingdom culturalKingdom = Kingdom.All.FirstOrDefault(k => !k.IsEliminated && k.Culture == settlementCulture);
                if (culturalKingdom?.Leader != null && buyerHero.GetRelation(culturalKingdom.Leader) >= minReputation)
                {
                    return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
                }
            }

            // Otherwise, block recruitment
            return -1;
        }
    }
}
