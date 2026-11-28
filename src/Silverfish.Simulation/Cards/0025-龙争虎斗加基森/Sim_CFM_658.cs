using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 后院保镖
// Backroom Bouncer
// 每当一个友方随从死亡，便获得+1 攻击力。
// Whenever a friendly minion dies, gain +1 Attack.
[CardSim("CFM_658")]
internal static class Sim_CFM_658
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.MinionDied, TriggerRelation.Friendly, [Sim_CFM_658e.Rule.ApplyTo(StatTarget.Source)]) { EntityMatch = TriggerEntityMatch.Other }],
    };
}
