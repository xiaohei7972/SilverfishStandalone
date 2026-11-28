using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 污手街惩罚者
// Grimestreet Enforcer
// 在你的回合结束时，使你手牌中的所有随从牌获得+1/+1。
// At the end of your turn, give all minions in your hand +1/+1.
[CardSim("CFM_639")]
internal static class Sim_CFM_639
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.TurnEnded, TriggerRelation.Friendly, [Sim_CFM_639e.Rule.ApplyTo(StatTarget.FriendlyHand, new CardFilter { Kind = EntityKind.Minion })])],
    };
}
