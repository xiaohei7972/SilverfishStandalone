using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 热心的酒保
// Friendly Bartender
// 在你的回合结束时，为你的英雄恢复#1点生命值。
// At the end of your turn, restore #1 Health to your_hero.
[CardSim("CFM_654")]
internal static class Sim_CFM_654
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.TurnEnded, TriggerRelation.Friendly, [new HealEffect(HealTarget.FriendlyHero, 1)])],
    };
}
