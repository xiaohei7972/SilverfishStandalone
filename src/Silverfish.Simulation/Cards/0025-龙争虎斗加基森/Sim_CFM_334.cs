using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 走私货物
// Smuggler's Crate
// 随机使你手牌中的一张野兽牌获得+2/+2。
// Give a random Beast in your hand +2/+2.
[CardSim("CFM_334")]
internal static class Sim_CFM_334
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [Sim_CFM_334e.Rule.ApplyTo(StatTarget.RandomFriendlyHandMinion, new CardFilter { MinionType = MinionType.Beast })],
    };
}
