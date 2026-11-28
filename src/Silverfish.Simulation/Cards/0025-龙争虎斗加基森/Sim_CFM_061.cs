using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 锦鱼人水语者
// Jinyu Waterspeaker
// 战吼：恢复#6点生命值。过载：（1）
// Battlecry: Restore #6 Health. Overload: (1)
[CardSim("CFM_061")]
internal static class Sim_CFM_061
{
    internal static PlayReqSet PlayReqs { get; } = new(
        [new(ErrorType.REQ_TARGET_IF_AVAILABLE)], []);
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new HealEffect(HealTarget.Selected, 6)],
    };
}
