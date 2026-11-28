using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 亡灵药剂师
// Mistress of Mixtures
// 亡语：为每个英雄恢复#4点生命值。
// Deathrattle: Restore #4 Health to each hero.
[CardSim("CFM_120")]
internal static class Sim_CFM_120
{
    internal static CardRules Rules { get; } = new()
    {
        Deathrattle = [new HealEffect(HealTarget.FriendlyHero, 4), new HealEffect(HealTarget.EnemyHero, 4)],
    };
}
