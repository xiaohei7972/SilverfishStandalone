using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 暗鳞劫掠者
// Grimscale Chum
// 战吼：随机使你手牌中的一张鱼人牌获得+1/+1。
// Battlecry: Give a random Murloc in your hand +1/+1.
[CardSim("CFM_650")]
internal static class Sim_CFM_650
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [Sim_CFM_650e.Rule.ApplyTo(StatTarget.RandomFriendlyHandMinion, new CardFilter { MinionType = MinionType.Murloc })],
    };
}
