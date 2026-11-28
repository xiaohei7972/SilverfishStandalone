using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 白眼大侠
// White Eyes
// 嘲讽，亡语： 将风暴守护者洗入你的牌库。
// Taunt Deathrattle: Shuffle 'The Storm Guardian' into your deck.
[CardSim("CFM_324")]
internal static class Sim_CFM_324
{
    internal static CardRules Rules { get; } = new()
    {
        Deathrattle = [new CreateCardEffect("CFM_324t", CardPlacement.ShuffleIntoDeck)],
    };
}
