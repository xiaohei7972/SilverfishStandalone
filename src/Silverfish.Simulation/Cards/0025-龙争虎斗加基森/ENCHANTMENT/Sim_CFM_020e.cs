using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 拉兹强化
// Raza Enchant
// 你的英雄技能的法力值消耗为（0）点。
// Your Hero Power costs (0).
internal static class Sim_CFM_020e
{
    internal static AddTemporaryCostAuraEffect Rule { get; } = new(EntityKind.HeroPower, CostModifierMode.Set, 0, ConsumedOnPlay: false, EnchantmentCardId: "CFM_020e", Persistent: true);
}
