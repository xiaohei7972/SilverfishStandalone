using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// “鲨鱼”加佐
// Genzo, the Shark
// 每当本随从攻击时，双方玩家抽若干数量的牌，直到拥有三张手牌。
// Whenever this attacks, both players draw until they have 3 cards.
[CardSim("CFM_808")]
internal static class Sim_CFM_808
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.AfterAttack, TriggerRelation.Friendly, [new DrawToHandSizeEffect(3, CardRecipient.Controller), new DrawToHandSizeEffect(3, CardRecipient.Opponent)]) { EntityMatch = TriggerEntityMatch.Self }],
    };
}
