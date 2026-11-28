using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 鱼死网破
// Sleep with the Fishes
// 对所有受伤的随从造成$3点 伤害。
// Deal $3 damage to all damaged minions.
[CardSim("CFM_716")]
internal static class Sim_CFM_716
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new DamageEffect(DamageTarget.AllMinions, 3) { DamagedOnly = true }],
    };
}
