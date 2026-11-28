using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 锋利无比
// Extra Sharp
// +1攻击力。
// +1 Attack.
internal static class Sim_CFM_651e
{
    internal const string CardId = "CFM_651e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 1));
}
