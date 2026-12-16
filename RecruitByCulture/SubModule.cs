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
        private const int MinReputationRequired = 50;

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

            IFaction buyerFaction = buyerHero.MapFaction;
            IFaction settlementFaction = settlement.MapFaction;

            // 1. Allow if the settlement belongs to your own kingdom/clan
            if (buyerFaction != null && buyerFaction == settlementFaction)
            {
                return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
            }

            // 2. Allow if the settlement matches the player's personal culture OR the player's kingdom/mercenary culture
            CultureObject settlementCulture = settlement.Culture;
            if (settlementCulture != null)
            {
                bool matchesPlayerCulture = buyerHero.Culture == settlementCulture;
                bool matchesFactionCulture = buyerFaction != null && buyerFaction.Culture == settlementCulture;

                if (matchesPlayerCulture || matchesFactionCulture)
                {
                    return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
                }
            }

            // 3. Foreign culture fallback: check reputation (50+) with the fief owner OR the kingdom's ruler
            Hero fiefOwner = settlement.OwnerClan?.Leader;
            if (fiefOwner != null && buyerHero.GetRelation(fiefOwner) >= MinReputationRequired)
            {
                return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
            }

            Hero kingdomRuler = settlementFaction?.Leader;
            if (kingdomRuler != null && buyerHero.GetRelation(kingdomRuler) >= MinReputationRequired)
            {
                return base.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);
            }

            // Otherwise, block recruitment
            return -1;
        }
    }
}
