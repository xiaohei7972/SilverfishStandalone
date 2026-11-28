using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 坚韧
// Fortitude
// +3生命值。
// +3 Health.
internal static class Sim_CFM_626e
{
    internal const string CardId = "CFM_626e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, MaximumHealth: 3));
}
