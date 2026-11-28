using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 污手玩具商
// Grimy Gadgeteer
// 在你的回合结束时，随机使你手牌中的一张随从牌获得+2/+2。
// At the end of your turn, give a random minion in your hand +2/+2.
[CardSim("CFM_754")]
internal static class Sim_CFM_754
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.TurnEnded, TriggerRelation.Friendly, [Sim_CFM_754e.Rule.ApplyTo(StatTarget.RandomFriendlyHandMinion, new CardFilter { Kind = EntityKind.Minion })])],
    };
}
