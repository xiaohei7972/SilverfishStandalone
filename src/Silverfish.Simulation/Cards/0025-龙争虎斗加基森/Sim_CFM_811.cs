using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 新月视界
// Lunar Visions
// 抽两张牌，抽到的随从牌法力值消耗减少（2）点。
// Draw 2 cards. Minions drawn cost (2) less.
[CardSim("CFM_811")]
internal static class Sim_CFM_811
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new DrawAndDiscountIfMatchesEffect(new CardFilter { Kind = EntityKind.Minion }, -2), new DrawAndDiscountIfMatchesEffect(new CardFilter { Kind = EntityKind.Minion }, -2)],
    };
}
