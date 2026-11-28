using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 军备宝箱
// Hidden Cache
// 奥秘：在你的对手使用一张随从牌后，随机使你手牌中的一张随从牌获得+2/+2。
// Secret: After your opponent plays a minion, give a random minion in your hand +2/+2.
[CardSim("CFM_026")]
internal static class Sim_CFM_026
{
    internal static CardRules Rules { get; } = new()
    {
        IsSecret = true,
        Triggers = [new(TriggerTiming.AfterMinionPlayed, TriggerRelation.Opponent, [Sim_CFM_026e.Rule.ApplyTo(StatTarget.RandomFriendlyHandMinion, new CardFilter { Kind = EntityKind.Minion })]) { Condition = new ZoneCountCondition(ConditionPlayer.Friendly, GameZone.Hand, NumberComparison.AtLeast, 1) { CardFilter = new CardFilter { Kind = EntityKind.Minion } } }],
    };
}
