using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 后街男巫
// Backstreet Leper
// 亡语：对敌方英雄造成2点伤害。
// Deathrattle: Deal 2 damage to the enemy hero.
[CardSim("CFM_646")]
internal static class Sim_CFM_646
{
    internal static CardRules Rules { get; } = new()
    {
        Deathrattle = [new DamageEffect(DamageTarget.EnemyHero, 2)],
    };
}
