using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 走私
// Smuggling
// 豺狼人土枪手使其获得+2/+2。
// +2/+2 from Shaky Zipgunner.
internal static class Sim_CFM_336e
{
    internal const string CardId = "CFM_336e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 2, MaximumHealth: 2));
}
