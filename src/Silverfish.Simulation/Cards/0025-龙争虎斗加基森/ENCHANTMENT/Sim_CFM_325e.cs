using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 装备
// Equipped
// +2攻击力。
// +2 Attack.
internal static class Sim_CFM_325e
{
    internal const string CardId = "CFM_325e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 2));
}
