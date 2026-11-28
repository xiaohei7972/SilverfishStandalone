using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 青玉秘藏
// Jade Stash
// 将三张“青玉护符”洗入你的 牌库。
// Shuffle 3 Jade Idols into your deck.
[CardSim("CFM_602b")]
internal static class Sim_CFM_602b
{
    internal static CardRules Rules { get; } = new()
    {
        IsPlayChoiceOption = true,
        OnPlay = [new CreateCardEffect("CFM_602", Placement: CardPlacement.ShuffleIntoDeck, Count: 3)],
    };
}
