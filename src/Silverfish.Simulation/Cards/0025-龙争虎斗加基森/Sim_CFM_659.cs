using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 加基森名媛
// Gadgetzan Socialite
// 战吼： 恢复#2点生命值。
// Battlecry: Restore #2_Health.
[CardSim("CFM_659")]
internal static class Sim_CFM_659
{
    // <legacy-play-requirements>
    internal static PlayReqSet PlayReqs { get; } = new(
        [new(ErrorType.REQ_TARGET_IF_AVAILABLE)],
        []);
    // </legacy-play-requirements>
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new HealEffect(HealTarget.Selected, 2)],
    };
}
