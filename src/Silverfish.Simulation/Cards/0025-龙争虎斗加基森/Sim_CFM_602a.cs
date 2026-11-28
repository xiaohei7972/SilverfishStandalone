using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 雕琢玉像
// Cut from Jade
// 召唤一个{0}的青玉魔像。@召唤一个青玉魔像。
// Summon a{1} {0} Jade Golem.@Summon a Jade Golem.
[CardSim("CFM_602a")]
internal static class Sim_CFM_602a
{
    internal static CardRules Rules { get; } = new()
    {
        IsPlayChoiceOption = true,
        OnPlay = [new SummonProgressiveMinionEffect(Sim_CFM_712_t01.TemplateIds)],
    };
}
