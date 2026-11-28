using Silverfish.Domain;
using Silverfish.Simulation;
using Xunit;

namespace Silverfish.Domain.Tests;

public sealed partial class GameSimulationTests
{
    [Fact]
    public void RandomHandBuffFiltersCandidatesAndSurvivesCheckpointAndPlay()
    {
        var buff = Spell("hand-buff") with
        {
            OnPlay = [new EnchantStatsEffect(StatTarget.RandomFriendlyHandMinion,
                new(StatModifierMode.Add, 2, 2))
                { CardFilter = new() { MaximumPrintedCost = 1 }, EnchantmentCardId = "test-hand-buff" }]
        };
        var simulator = new GameSimulator([Hero, buff, Minion("small", 1, 2),
            Minion("large", 4, 4, 4), Spell("plain")]);
        var state = Create(simulator, First,
            Player(First, FirstHero) with { Zones = Zones((GameZone.Play, [10]), (GameZone.Hand, [11, 12, 13, 14, 15])) },
            Player(Second, SecondHero) with { Zones = Zones((GameZone.Play, [20]), (GameZone.Hand, [21])) },
            Card(11, "hand-buff", First), Card(12, "small", First), Card(13, "small", First),
            Card(14, "large", First), Card(15, "plain", First), Card(21, "small", Second));
        var action = new SimulationAction(SimulationActionKind.PlayCard, First, new(11));
        Assert.Contains(action, simulator.LegalActions(state));
        Assert.NotNull(simulator.CheckAction(state, action with { Target = SecondHero }));
        var distribution = simulator.ApplyDistribution(state, action);
        Assert.True(distribution.IsExact);
        Assert.Equal(2, distribution.Outcomes.Length);
        var chosen = new HashSet<EntityId>();
        foreach (var outcome in distribution.Outcomes)
        {
            var result = outcome.Result;
            var id = Assert.Single(new[] { new EntityId(12), new EntityId(13) },
                id => !result.State.Entities[id].Enchantments.IsEmpty);
            chosen.Add(id);
            Assert.Equal(0.5, outcome.Probability, precision: 10);
            Assert.Equal("test-hand-buff", Assert.Single(result.State.Entities[id].Enchantments).CardId);
            Assert.Equal("test-hand-buff", Assert.Single(result.Events, e => e.Kind == SimulationEventKind.EnchantmentApplied).EnchantmentCardId);
            foreach (var excluded in new[] { 14, 15, 21 })
                Assert.Empty(result.State.Entities[new(excluded)].Enchantments);
            var restored = RestoreKarazhanState(simulator, result.State);
            var played = simulator.Apply(restored, new(SimulationActionKind.PlayCard, First, id, Position: 0)).State;
            Assert.Equal(3, played.Entities[id].Character!.Attack);
            Assert.Equal(4, played.Entities[id].Character!.Health);
        }
        Assert.Equal(2, chosen.Count);
        Assert.Empty(state.Entities[new(12)].Enchantments);
        Assert.Empty(state.Entities[new(13)].Enchantments);
    }

    [Fact]
    public void RandomHandBuffWithoutEligibleMinionsIsLegalAndDoesNotConsumeRandomness()
    {
        var buff = Spell("hand-buff") with { OnPlay = [new EnchantStatsEffect(StatTarget.RandomFriendlyHandMinion, new(StatModifierMode.Add, 1, 1))] };
        var simulator = new GameSimulator([Hero, buff, Spell("plain"), Minion("unit", 1, 1)]);
        var state = Create(simulator, First,
            Player(First, FirstHero) with { Zones = Zones((GameZone.Play, [10]), (GameZone.Hand, [11, 12]), (GameZone.Deck, [13])) },
            Player(Second, SecondHero), Card(11, "hand-buff", First), Card(12, "plain", First), Card(13, "unit", First));
        var action = new SimulationAction(SimulationActionKind.PlayCard, First, new(11));
        Assert.Null(simulator.CheckAction(state, action));
        var result = simulator.Apply(state, action);
        Assert.Equal(state.RandomState, result.State.RandomState);
        Assert.DoesNotContain(result.Events, e => e.Kind == SimulationEventKind.EnchantmentApplied);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OpponentHandSummonDoesNotPlayBattlecryAndRespectsBoardCapacity(bool full)
    {
        var pull = Minion("pull", 2, 6) with { OnPlay = [new SummonFromHandEffect(Recipient: CardRecipient.Opponent)] };
        var victim = Minion("victim", 1, 2) with { OnPlay = [new GainArmorEffect(5)] };
        var simulator = new GameSimulator([Hero, pull, victim, Spell("plain")]);
        var board = full ? Enumerable.Range(30, 7).ToArray() : Array.Empty<int>();
        var state = Create(simulator, First,
            Player(First, FirstHero) with { Zones = Zones((GameZone.Play, [10]), (GameZone.Hand, [11])) },
            Player(Second, SecondHero) with { Zones = Zones((GameZone.Play, [20, .. board]), (GameZone.Hand, [21, 22])) },
            [Card(11, "pull", First), Card(21, "victim", Second), Card(22, "plain", Second), .. board.Select(id => InPlay(id, "victim", Second, id, 1, 2))]);
        var action = new SimulationAction(SimulationActionKind.PlayCard, First, new(11), Position: 0);
        Assert.Null(simulator.CheckAction(state, action));
        var result = simulator.Apply(state, action);
        Assert.Equal(full ? GameZone.Hand : GameZone.Play, result.State.LocationOf(new(21)).Zone);
        Assert.Equal(GameZone.Hand, result.State.LocationOf(new(22)).Zone);
        Assert.Equal(Second, result.State.Entities[new(21)].Controller);
        Assert.Equal(0, result.State.Entities[SecondHero].Character!.Armor);
        Assert.DoesNotContain(result.Events, e => e.Kind == SimulationEventKind.CardPlayed && e.Source == new EntityId(21));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NoDuplicatesConditionUsesCurrentDeckRatherThanHand(bool duplicate)
    {
        var payoff = Spell("payoff") with { OnPlay = [new ConditionalEffect(new NoDuplicatesInDeckCondition(), [new GainArmorEffect(5)])] };
        var simulator = new GameSimulator([Hero, payoff, Spell("a"), Spell("b")]);
        var state = Create(simulator, First,
            Player(First, FirstHero) with { Zones = Zones((GameZone.Play, [10]), (GameZone.Hand, [11, 14]), (GameZone.Deck, [12, 13])) },
            Player(Second, SecondHero), Card(11, "payoff", First), Card(12, "a", First),
            Card(13, duplicate ? "a" : "b", First), Card(14, "a", First));
        var action = new SimulationAction(SimulationActionKind.PlayCard, First, new(11));
        Assert.Null(simulator.CheckAction(state, action));
        var result = simulator.Apply(RestoreKarazhanState(simulator, state), action);
        Assert.Equal(duplicate ? 0 : 5, result.State.Entities[FirstHero].Character!.Armor);
    }
}

public sealed partial class GameSimulationTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(8, 9)]
    [InlineData(29, 30)]
    [InlineData(30, 30)]
    public void ProgressiveMinionRetainsCounterAndPrintedStatsAfterCheckpoint(int previous, int expected)
    {
        var spell = Spell("jade-test") with { OnPlay = [new SummonProgressiveMinionEffect(["one", "four", "seven", "twenty"])] };
        var simulator = new GameSimulator([Hero, spell, Minion("one", 1, 1), Minion("four", 4, 4), Minion("seven", 7, 7), Minion("twenty", 20, 20)]);
        var state = Create(simulator, First,
            KarazhanPlayer(First, FirstHero) with { JadeGolemCount = previous, Zones = Zones((GameZone.Play, [10]), (GameZone.Hand, [11])) },
            KarazhanPlayer(Second, SecondHero), Card(11, "jade-test", First));
        var action = new SimulationAction(SimulationActionKind.PlayCard, First, new(11));
        Assert.Null(simulator.CheckAction(state, action));
        Assert.NotNull(simulator.CheckAction(state, action with { Target = SecondHero }));
        var restored = RestoreKarazhanState(simulator, simulator.Apply(state, action).State);
        Assert.Equal(expected, restored.Players[First].JadeGolemCount);
        var jade = restored.Entities[Assert.Single(restored.Players[First].In(GameZone.Play), id => id != FirstHero)];
        Assert.Equal(expected, jade.Character!.Attack);
        Assert.Equal(expected, jade.Character.Health);
        Assert.Equal(new PrintedStatOverride(Math.Min(expected, 10), expected, expected), jade.PrintedStats);
    }

    [Fact]
    public void DeckListenerSummonsOriginalEntityAfterPlayingMatchingCard()
    {
        var listener = Minion("deck-listener", 1, 1) with
        {
            InDeckTriggers = [new(TriggerTiming.AfterCardPlayed, TriggerRelation.Friendly, [new SummonSelfFromDeckEffect()])
            { CardFilter = new CardFilter { MinionType = MinionType.Pirate } }]
        };
        var pirate = Minion("pirate-test", 2, 2) with { Definition = new("pirate-test", EntityKind.Minion, 1, 2, 2) { MinionTypes = MinionType.Pirate } };
        var simulator = new GameSimulator([Hero, listener, pirate]);
        var state = Create(simulator, First,
            KarazhanPlayer(First, FirstHero) with { Zones = Zones((GameZone.Play, [10]), (GameZone.Hand, [11]), (GameZone.Deck, [12])) },
            KarazhanPlayer(Second, SecondHero), Card(11, "pirate-test", First), Card(12, "deck-listener", First));
        var result = simulator.Apply(state, new(SimulationActionKind.PlayCard, First, new(11), Position: 0));
        Assert.Equal(GameZone.Play, result.State.LocationOf(new(12)).Zone);
        Assert.Empty(result.State.Players[First].In(GameZone.Deck));
    }
}
