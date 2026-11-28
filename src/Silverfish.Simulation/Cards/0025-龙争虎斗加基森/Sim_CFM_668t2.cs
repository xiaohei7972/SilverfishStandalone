using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 魅影歹徒
// Doppelgangster
// 战吼：召唤本随从的两个复制。
// Battlecry: Summon 2 copies of this minion.
[CardSim("CFM_668t2")]
internal static class Sim_CFM_668t2
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new SummonCopyEffect(EffectTarget.Source), new SummonCopyEffect(EffectTarget.Source)],
    };
}
