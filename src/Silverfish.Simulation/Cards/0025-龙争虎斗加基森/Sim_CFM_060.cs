using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 猩红法力浮龙
// Red Mana Wyrm
// 每当你施放一个法术，便获得 +2攻击力。
// Whenever you cast a spell, gain +2 Attack.
[CardSim("CFM_060")]
internal static class Sim_CFM_060
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.AfterSpellResolved, TriggerRelation.Friendly, [Sim_CFM_060e.Rule.ApplyTo(StatTarget.Source)])],
    };
}
