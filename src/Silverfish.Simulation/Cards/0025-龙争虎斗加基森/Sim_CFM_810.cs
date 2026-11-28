using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 野猪骑士蕾瑟兰
// Leatherclad Hogleader
// 战吼：如果你的对手拥有6张或者更多手牌，便获得冲锋。
// Battlecry: If your opponent has 6 or more cards in hand, gain Charge.
[CardSim("CFM_810")]
internal static class Sim_CFM_810
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new ConditionalEffect(new ZoneCountCondition(ConditionPlayer.Opponent, GameZone.Hand, NumberComparison.AtLeast, 6), [new EnchantStatsEffect(StatTarget.Source) { GrantedTag = GAME_TAG.CHARGE }])],
    };
}
