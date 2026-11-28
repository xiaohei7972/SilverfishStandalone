using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 瘟疫鼠群
// Rat Pack
// 亡语：召唤若干个1/1的老鼠，数量等同于本随从的攻击力。
// Deathrattle: Summon a number of 1/1 Rats equal _to this minion's Attack.
[CardSim("CFM_316")]
internal static class Sim_CFM_316
{
    internal static CardRules Rules { get; } = new()
    {
        Deathrattle = [new DeathrattleAttackSummonEffect("CFM_316t")],
    };
}
