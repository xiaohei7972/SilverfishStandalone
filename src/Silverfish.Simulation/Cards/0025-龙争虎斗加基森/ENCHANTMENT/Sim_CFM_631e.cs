using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 黄铜指虎使其获得属性值提高。
// Increased stats from Brass Knuckles.
internal static class Sim_CFM_631e
{
    internal const string CardId = "CFM_631e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 1, MaximumHealth: 1));
}
