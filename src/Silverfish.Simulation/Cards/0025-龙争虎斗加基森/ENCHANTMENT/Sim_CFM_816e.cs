using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 变大
// Get Big
// +3/+3。
// +3/+3.
internal static class Sim_CFM_816e
{
    internal const string CardId = "CFM_816e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 3, MaximumHealth: 3));
}
