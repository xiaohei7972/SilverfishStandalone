using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 野猪骑士斯派克
// Spiked Hogrider
// 战吼：如果有敌方随从拥有嘲讽，便获得冲锋。
// Battlecry: If an enemy minion has Taunt, gain_Charge.
[CardSim("CFM_688")]
internal static class Sim_CFM_688
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new ConditionalEffect(new ZoneCountCondition(ConditionPlayer.Opponent, GameZone.Play, NumberComparison.AtLeast, 1) { CardFilter = new CardFilter { Kind = EntityKind.Minion, HasTaunt = true } }, [new EnchantStatsEffect(StatTarget.Source) { GrantedTag = GAME_TAG.CHARGE }])],
    };
}
