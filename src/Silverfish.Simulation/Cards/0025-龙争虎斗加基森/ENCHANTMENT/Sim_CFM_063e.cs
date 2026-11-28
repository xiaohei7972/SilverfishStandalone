using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 化学怪人
// Kooky Chemistry
// 化学怪人使其攻击力和生命值互换。
// Attack and Health have been swapped by Kooky Chemist.
internal static class Sim_CFM_063e
{
    internal const string CardId = "CFM_063e";
    internal static DynamicStatChangeEffect ApplyTo(StatTarget target) => new(target, DynamicStatMode.SwapAttackAndHealth, CardId);
}
