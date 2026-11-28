using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 唐·汉古
// Don Han'Cho
// 战吼：随机使你手牌中的一张随从牌获得+5/+5。
// Battlecry: Give a random minion in your hand +5/+5.
[CardSim("CFM_685")]
internal static class Sim_CFM_685
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [Sim_CFM_685e.Rule.ApplyTo(StatTarget.RandomFriendlyHandMinion, new CardFilter { Kind = EntityKind.Minion })],
    };
}
