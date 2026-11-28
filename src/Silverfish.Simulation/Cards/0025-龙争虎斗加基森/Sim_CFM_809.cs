using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 野猪骑士塔纳利
// Tanaris Hogchopper
// 战吼：如果你的对手没有手牌，便获得 冲锋。
// Battlecry: If your opponent's hand is empty, gain Charge.
[CardSim("CFM_809")]
internal static class Sim_CFM_809
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new ConditionalEffect(new ZoneCountCondition(ConditionPlayer.Opponent, GameZone.Hand, NumberComparison.Equal, 0), [new EnchantStatsEffect(StatTarget.Source) { GrantedTag = GAME_TAG.CHARGE }])],
    };
}
