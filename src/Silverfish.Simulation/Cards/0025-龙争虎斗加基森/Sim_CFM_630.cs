using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 伪造的幸运币
// Counterfeit Coin
// 在本回合中，获得一个法力 水晶。
// Gain 1 Mana Crystal this turn only.
[CardSim("CFM_630")]
internal static class Sim_CFM_630
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new ChangeManaEffect(ManaOperation.GainTemporary, 1)],
    };
}
