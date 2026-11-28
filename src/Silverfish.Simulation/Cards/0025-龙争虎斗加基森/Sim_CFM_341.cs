using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 女警萨莉
// Sergeant Sally
// 亡语：对所有敌方随从造成等同于本随从攻击力的伤害。
// Deathrattle: Deal damage equal to this minion's Attack to all enemy minions.
[CardSim("CFM_341")]
internal static class Sim_CFM_341
{
    internal static CardRules Rules { get; } = new()
    {
        Deathrattle = [new DeathrattleAttackDamageEffect(DamageTarget.EnemyMinions)],
    };
}
