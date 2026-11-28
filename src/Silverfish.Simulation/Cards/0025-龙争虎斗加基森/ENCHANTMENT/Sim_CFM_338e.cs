using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 穴居人驯兽师使其获得+1/+1。
// +1/+1 from Trogg Beastrager.
internal static class Sim_CFM_338e
{
    internal const string CardId = "CFM_338e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 1, MaximumHealth: 1));
}
