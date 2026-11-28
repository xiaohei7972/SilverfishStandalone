using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 黄铜指虎
// Brass Knuckles
// 在你的英雄攻击后，随机使你手牌中的一张随从牌获得+1/+1。
// After your hero attacks, give a random minion in your hand +1/+1.
[CardSim("CFM_631")]
internal static class Sim_CFM_631
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.AfterHeroAttack, TriggerRelation.Friendly, [Sim_CFM_631e.Rule.ApplyTo(StatTarget.RandomFriendlyHandMinion, new CardFilter { Kind = EntityKind.Minion })])],
    };
}
