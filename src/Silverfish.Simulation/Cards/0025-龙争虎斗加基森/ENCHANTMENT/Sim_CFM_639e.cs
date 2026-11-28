using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 污手街惩罚者使其获得属性值提高。
// Increased stats from Grimestreet Enforcer.
internal static class Sim_CFM_639e
{
    internal const string CardId = "CFM_639e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 1, MaximumHealth: 1));
}
