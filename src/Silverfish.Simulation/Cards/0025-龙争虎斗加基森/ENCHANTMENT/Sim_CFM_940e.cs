using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 越发气盛
// Knows Another Guy
// +1/+2。
// +1/+2.
internal static class Sim_CFM_940e
{
    internal const string CardId = "CFM_940e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 1, MaximumHealth: 2));
}
