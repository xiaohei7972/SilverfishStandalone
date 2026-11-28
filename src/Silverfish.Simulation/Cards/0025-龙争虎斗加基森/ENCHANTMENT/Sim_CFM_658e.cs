using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 拦截
// Cut Off
// 攻击力提高。
// Increased Attack.
internal static class Sim_CFM_658e
{
    internal const string CardId = "CFM_658e";
    internal static StatEnchantmentRule Rule { get; } = new(CardId, new(StatModifierMode.Add, Attack: 1));
}
