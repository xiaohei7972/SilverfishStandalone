using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 龙息药水
// Dragonfire Potion
// 对所有非龙随从造成$5点伤害。
// Deal $5 damage to all minions except Dragons.
[CardSim("CFM_662")]
internal static class Sim_CFM_662
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new DamageEffect(DamageTarget.AllMinions, 5) { ExcludeMinionType = MinionType.Dragon }],
    };
}
