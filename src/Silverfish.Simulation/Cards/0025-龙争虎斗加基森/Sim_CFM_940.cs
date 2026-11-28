using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 盛气凌人
// I Know a Guy
// 发现一张嘲讽随从牌。使其获得+1/+2。
// Discover a Taunt minion. Give it +1/+2.
[CardSim("CFM_940")]
internal static class Sim_CFM_940
{
    internal static CardRules Rules { get; } = new()
    {
        ChooseAfterPlay = new DiscoverCardChoice(new CardFilter { Kind = EntityKind.Minion, HasTaunt = true }) { Modifier = Sim_CFM_940e.Rule.Modifier, EnchantmentCardId = Sim_CFM_940e.CardId },
    };
}
