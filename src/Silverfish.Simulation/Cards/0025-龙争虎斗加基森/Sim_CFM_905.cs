using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 三教九流
// Small-Time Recruits
// 从你的牌库中抽三张法力值消耗为（1）的随从牌。
// Draw three 1-Cost minions from your deck.
[CardSim("CFM_905")]
internal static class Sim_CFM_905
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new DrawMatchingEffect(new CardFilter { Kind = EntityKind.Minion, MinimumPrintedCost = 1, MaximumPrintedCost = 1 }, 3)],
    };
}
