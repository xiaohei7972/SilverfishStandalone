using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 教导有方
// Trained
// +2/+2。
// +2/+2.
internal static class Sim_CFM_694e
{
    internal const string CardId = "CFM_694e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 2, MaximumHealth: 2));
}
