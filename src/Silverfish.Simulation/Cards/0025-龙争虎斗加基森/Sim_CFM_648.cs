using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 犯罪高手
// Big-Time Racketeer
// 战吼：召唤一个6/6的食人魔。
// Battlecry: Summon a 6/6_Ogre.
[CardSim("CFM_648")]
internal static class Sim_CFM_648
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new SummonEffect("CFM_648t", SummonPlacement.RightOfSource)],
    };
}
