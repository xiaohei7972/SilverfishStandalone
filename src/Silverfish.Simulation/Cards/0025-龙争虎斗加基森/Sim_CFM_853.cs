using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 污手街走私者
// Grimestreet Smuggler
// 战吼：随机使你手牌中的一张随从牌获得+1/+1。
// Battlecry: Give a random minion in your hand +1/+1.
[CardSim("CFM_853")]
internal static class Sim_CFM_853
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [Sim_CFM_853e.Rule.ApplyTo(StatTarget.RandomFriendlyHandMinion, new CardFilter { Kind = EntityKind.Minion })],
    };
}
