using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 暗金教恶魔商贩
// Kabal Trafficker
// 在你的回合结束时，随机将一张恶魔牌置入你的手牌。
// At the end of your turn, add a random Demon to your hand.
[CardSim("CFM_663")]
internal static class Sim_CFM_663
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.TurnEnded, TriggerRelation.Friendly, [new CreateRandomMatchingCardEffect(new CardFilter { MinionType = MinionType.Demon })])],
    };
}
