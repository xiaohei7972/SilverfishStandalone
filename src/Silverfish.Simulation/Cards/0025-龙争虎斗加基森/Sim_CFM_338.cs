using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 穴居人驯兽师
// Trogg Beastrager
// 战吼：随机使你手牌中的一张野兽牌获得+1/+1。
// Battlecry: Give a random Beast in your hand +1/+1.
[CardSim("CFM_338")]
internal static class Sim_CFM_338
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [Sim_CFM_338e.Rule.ApplyTo(StatTarget.RandomFriendlyHandMinion, new CardFilter { MinionType = MinionType.Beast })],
    };
}
