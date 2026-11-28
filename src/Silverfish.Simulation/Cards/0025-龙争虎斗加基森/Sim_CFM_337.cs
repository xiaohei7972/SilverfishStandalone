using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 食人鱼喷枪
// Piranha Launcher
// 在你的英雄攻击后，召唤一个1/1的食人鱼。
// After your hero attacks, summon a 1/1 Piranha.
[CardSim("CFM_337")]
internal static class Sim_CFM_337
{
    internal static CardRules Rules { get; } = new()
    {
        Triggers = [new(TriggerTiming.AfterHeroAttack, TriggerRelation.Friendly, [new SummonEffect("CFM_337t", SummonPlacement.Default)])],
    };
}
