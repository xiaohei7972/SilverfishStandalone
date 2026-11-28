using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 吹箭鱼人
// Blowgill Sniper
// 战吼：造成1点伤害。
// Battlecry: Deal 1 damage.
[CardSim("CFM_647")]
internal static class Sim_CFM_647
{
    internal static PlayReqSet PlayReqs { get; } = new(
        [new(ErrorType.REQ_TARGET_IF_AVAILABLE)], []);
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new DamageEffect(DamageTarget.Selected, 1)],
    };
}
