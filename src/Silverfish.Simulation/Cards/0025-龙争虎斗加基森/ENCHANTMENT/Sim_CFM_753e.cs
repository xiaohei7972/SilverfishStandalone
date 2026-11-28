using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 污手街供货商使其获得+1/+1。
// +1/+1 from Grimestreet Outfitter.
internal static class Sim_CFM_753e
{
    internal const string CardId = "CFM_753e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 1, MaximumHealth: 1));
}
