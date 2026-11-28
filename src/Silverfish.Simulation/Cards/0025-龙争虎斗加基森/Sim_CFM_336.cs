using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 豺狼人土枪手
// Shaky Zipgunner
// 亡语：随机使你手牌中的一张随从牌获得+2/+2。
// Deathrattle: Give a random minion in your hand +2/+2.
[CardSim("CFM_336")]
internal static class Sim_CFM_336
{
    internal static CardRules Rules { get; } = new()
    {
        Deathrattle = [Sim_CFM_336e.Rule.ApplyTo(StatTarget.RandomFriendlyHandMinion, new CardFilter { Kind = EntityKind.Minion })],
    };
}
