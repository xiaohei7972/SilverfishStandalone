using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 大富翁比尔杜
// Auctionmaster Beardo
// 在你施放一个法术后，复原你的 英雄技能。
// After you cast a spell, refresh your Hero Power.
[CardSim("CFM_807")]
internal static class Sim_CFM_807
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.AfterSpellResolved, TriggerRelation.Friendly, [new RefreshHeroPowerEffect()])],
    };
}
