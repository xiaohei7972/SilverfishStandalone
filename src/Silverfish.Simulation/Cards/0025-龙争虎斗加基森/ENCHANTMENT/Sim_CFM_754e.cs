using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 污手玩具商使其获得属性值提高。
// Increased stats from Grimy Gadgeteer.
internal static class Sim_CFM_754e
{
    internal const string CardId = "CFM_754e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 2, MaximumHealth: 2));
}
