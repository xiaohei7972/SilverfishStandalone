using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 海盗帕奇斯
// Patches the Pirate
// 在你使用一张海盗牌后，从你的牌库中召唤本随从。
// After you play a Pirate, summon this minion from your deck.
[CardSim("CFM_637")]
internal static class Sim_CFM_637
{
    internal static CardRules Rules { get; } = new()
    {
        InDeckTriggers = [new(TriggerTiming.AfterCardPlayed, TriggerRelation.Friendly, [new SummonSelfFromDeckEffect()]) { CardFilter = new CardFilter { MinionType = MinionType.Pirate } }],
    };
}
