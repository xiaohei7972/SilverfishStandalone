using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 无证药剂师
// Unlicensed Apothecary
// 在你召唤一个随从后，对你的英雄造成5点伤害。
// After you summon a minion, deal 5 damage to_your hero.
[CardSim("CFM_900")]
internal static class Sim_CFM_900
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.AfterMinionSummoned, TriggerRelation.Friendly, [new DamageEffect(DamageTarget.FriendlyHero, 5)]) { EntityMatch = TriggerEntityMatch.Other }],
    };
}
