using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 雄斑虎
// Alleycat
// 战吼：召唤一个1/1的雌斑虎。
// Battlecry: Summon a 1/1_Cat.
[CardSim("CFM_315")]
internal static class Sim_CFM_315
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new SummonEffect("CFM_315t", SummonPlacement.RightOfSource)],
    };
}
