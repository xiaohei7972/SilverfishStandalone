using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 缩小
// Shrunk
// 在本回合中-3攻击力。
// -3 Attack this turn.
internal static class Sim_CFM_661e
{
    internal const string CardId = "CFM_661e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: -3), EnchantmentDuration.CurrentTurn);
}
