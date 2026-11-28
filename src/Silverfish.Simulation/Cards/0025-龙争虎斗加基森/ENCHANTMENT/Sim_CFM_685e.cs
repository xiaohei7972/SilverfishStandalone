using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 唐·汉古使其获得+5/+5。
// +5/+5 from Don Han'Cho.
internal static class Sim_CFM_685e
{
    internal const string CardId = "CFM_685e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 5, MaximumHealth: 5));
}
