using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MyFirstCharacter.MyFirstCharacterCode.Cards;

namespace MyFirstCharacter.MyFirstCharacterCode.Cards;

[Pool(typeof(ColorlessCardPool))]
public class GoWhiteBoyGo() : MyFirstCharacterCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        List<CardPoolModel> list = Owner.UnlockState.CharacterCardPools.ToList();
        if (list.Count > 1)
            list.Remove(Owner.Character.CardPool);
        
        var regentCards = new CardModel[91]
        {
          ModelDb.Card<Alignment>(),
          ModelDb.Card<Arsenal>(),
          ModelDb.Card<AstralPulse>(),
          ModelDb.Card<BeatIntoShape>(),
          ModelDb.Card<Begone>(),
          ModelDb.Card<BigBang>(),
          ModelDb.Card<BlackHole>(),
          ModelDb.Card<Bombardment>(),
          ModelDb.Card<Bulwark>(),
          ModelDb.Card<BundleOfJoy>(),
          ModelDb.Card<CelestialMight>(),
          ModelDb.Card<Charge>(),
          ModelDb.Card<ChildOfTheStars>(),
          ModelDb.Card<CloakOfStars>(),
          ModelDb.Card<CollisionCourse>(),
          ModelDb.Card<Comet>(),
          ModelDb.Card<Conqueror>(),
          ModelDb.Card<Constellation>(),
          ModelDb.Card<Convergence>(),
          ModelDb.Card<CosmicIndifference>(),
          ModelDb.Card<CrashLanding>(),
          ModelDb.Card<CrescentSpear>(),
          ModelDb.Card<CrushUnder>(),
          ModelDb.Card<DecisionsDecisions>(),
          ModelDb.Card<DefendRegent>(),
          ModelDb.Card<Devastate>(),
          ModelDb.Card<DyingStar>(),
          ModelDb.Card<FallingStar>(),
          ModelDb.Card<ForegoneConclusion>(),
          ModelDb.Card<Furnace>(),
          ModelDb.Card<GammaBlast>(),
          ModelDb.Card<GatherLight>(),
          ModelDb.Card<Genesis>(),
          ModelDb.Card<Glimmer>(),
          ModelDb.Card<Glitterstream>(),
          ModelDb.Card<Glow>(),
          ModelDb.Card<Guards>(),
          ModelDb.Card<GuidingStar>(),
          ModelDb.Card<HammerTime>(),
          ModelDb.Card<HeavenlyDrill>(),
          ModelDb.Card<Hegemony>(),
          ModelDb.Card<HeirloomHammer>(),
          ModelDb.Card<HiddenCache>(),
          ModelDb.Card<IAmInvincible>(),
          ModelDb.Card<KinglyKick>(),
          ModelDb.Card<KinglyPunch>(),
          ModelDb.Card<KnockoutBlow>(),
          ModelDb.Card<KnowThyPlace>(),
          ModelDb.Card<Largesse>(),
          ModelDb.Card<LunarBlast>(),
          ModelDb.Card<MakeItSo>(),
          ModelDb.Card<ManifestAuthority>(),
          ModelDb.Card<MeteorShower>(),
          ModelDb.Card<MonarchsGaze>(),
          ModelDb.Card<Monologue>(),
          ModelDb.Card<NeutronAegis>(),
          ModelDb.Card<Orbit>(),
          ModelDb.Card<PaleBlueDot>(),
          ModelDb.Card<Parry>(),
          ModelDb.Card<ParticleWall>(),
          ModelDb.Card<Patter>(),
          ModelDb.Card<PhotonCut>(),
          ModelDb.Card<Plot>(),
          ModelDb.Card<PillarOfCreation>(),
          ModelDb.Card<Prophesize>(),
          ModelDb.Card<Quasar>(),
          ModelDb.Card<Radiate>(),
          ModelDb.Card<RefineBlade>(),
          ModelDb.Card<Reflect>(),
          ModelDb.Card<Resonance>(),
          ModelDb.Card<RoyalGamble>(),
          ModelDb.Card<Royalties>(),
          ModelDb.Card<SeekingEdge>(),
          ModelDb.Card<SevenStars>(),
          ModelDb.Card<ShiningStrike>(),
          ModelDb.Card<SolarStrike>(),
          ModelDb.Card<SpectrumShift>(),
          ModelDb.Card<SpoilsOfBattle>(),
          ModelDb.Card<Stardust>(),
          ModelDb.Card<StrikeRegent>(),
          ModelDb.Card<SummonForth>(),
          ModelDb.Card<Supermassive>(),
          ModelDb.Card<SwordSage>(),
          ModelDb.Card<Terraforming>(),
          ModelDb.Card<TheSealedThrone>(),
          ModelDb.Card<TheSmith>(),
          ModelDb.Card<Tutor>(),
          ModelDb.Card<Tyranny>(),
          ModelDb.Card<Venerate>(),
          ModelDb.Card<VoidForm>(),
          ModelDb.Card<WroughtInWar>()
        };
        
        // IEnumerable<CardModel> forCombat = CardFactory.GetForCombat(
        //     Owner, list.SelectMany((Func<CardPoolModel, IEnumerable<CardModel>>)
        //         (c => c.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint))),
        //     CardPile.MaxCardsInHand - CardPile.GetCards(Owner, PileType.Hand).Count(), Owner.RunState.Rng.CombatCardGeneration)
        //     .ToList();
        
        IEnumerable<CardModel> forCombat = CardFactory.GetForCombat(
            Owner, list.SelectMany((Func<CardPoolModel, IEnumerable<CardModel>>)
                (c => c.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint).Where( 
                        regentCards.Contains)
                )),
                CardPile.MaxCardsInHand - CardPile.GetCards(Owner, PileType.Hand).Count(),
                Owner.RunState.Rng.CombatCardGeneration)
            .ToList();
        if (IsUpgraded)
        {
            foreach (CardModel card in forCombat)
            {
                if (IsUpgraded)
                    CardCmd.Upgrade(card);
            }
        }
        await CardPileCmd.AddGeneratedCardsToCombat(forCombat, PileType.Hand, Owner);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}