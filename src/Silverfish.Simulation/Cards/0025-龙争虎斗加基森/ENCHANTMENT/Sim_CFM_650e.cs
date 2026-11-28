using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 暗鳞劫掠者使其获得+1/+1。
// +1/+1 from Grimscale Chum.
internal static class Sim_CFM_650e
{
    internal const string CardId = "CFM_650e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 1, MaximumHealth: 1));
}
