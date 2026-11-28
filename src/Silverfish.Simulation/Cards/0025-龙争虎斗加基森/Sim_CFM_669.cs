using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 穴居人强盗
// Burgly Bully
// 每当你的对手施放一个法术，将一张幸运币置入你的手牌。
// Whenever your opponent casts a spell, add a Coin to your hand.
[CardSim("CFM_669")]
internal static class Sim_CFM_669
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.AfterSpellResolved, TriggerRelation.Opponent, [new CreateCardEffect("GAME_005")])],
    };
}
