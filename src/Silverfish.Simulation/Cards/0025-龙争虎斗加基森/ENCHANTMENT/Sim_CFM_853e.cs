using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 污手街走私者使其获得+1/+1。
// +1/+1 from Grimestreet Smuggler.
internal static class Sim_CFM_853e
{
    internal const string CardId = "CFM_853e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 1, MaximumHealth: 1));
}
