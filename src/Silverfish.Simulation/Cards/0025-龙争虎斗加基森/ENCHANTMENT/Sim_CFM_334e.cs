using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 走私货物使其获得+2/+2。
// +2/+2 from Smuggler's Crate.
internal static class Sim_CFM_334e
{
    internal const string CardId = "CFM_334e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 2, MaximumHealth: 2));
}
