using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 青玉绽放
// Jade Blossom
// 召唤一个{0}的青玉魔像，获得一个空的法力水晶。@召唤一个青玉魔像，获得一个空的法力水晶。
// Summon a{1} {0} Jade Golem. Gain an empty Mana Crystal.@Summon a Jade Golem. Gain an empty Mana Crystal.
[CardSim("CFM_713")]
internal static class Sim_CFM_713
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new SummonProgressiveMinionEffect(Sim_CFM_712_t01.TemplateIds), new ChangeManaEffect(ManaOperation.GainEmpty, 1)],
    };
}
