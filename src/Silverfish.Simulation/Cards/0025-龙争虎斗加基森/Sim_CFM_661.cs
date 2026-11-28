using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 缩小药水
// Pint-Size Potion
// 在本回合中，使所有敌方随从获得-3攻击力。
// Give all enemy minions -3 Attack this turn only.
[CardSim("CFM_661")]
internal static class Sim_CFM_661
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [Sim_CFM_661e.Rule.ApplyTo(StatTarget.EnemyMinions)],
    };
}
