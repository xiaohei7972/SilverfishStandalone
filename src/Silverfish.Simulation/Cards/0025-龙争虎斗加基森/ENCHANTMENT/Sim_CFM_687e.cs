using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 免费法术
// Free Spell
// 在本回合中，你所施放的下一个法术的法力值消耗为（0）点。
// The next spell you cast this turn costs (0).
internal static class Sim_CFM_687e
{
    internal static AddTemporaryCostAuraEffect Rule { get; } = new(EntityKind.Spell, CostModifierMode.Set, 0, ConsumedOnPlay: true, EnchantmentCardId: "CFM_687e", Persistent: false);
}
