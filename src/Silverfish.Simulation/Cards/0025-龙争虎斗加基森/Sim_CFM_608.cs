using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 爆晶药水
// Blastcrystal Potion
// 消灭一个随从，和你的一个法力水晶。
// Destroy a minion and one of your Mana Crystals.
[CardSim("CFM_608")]
internal static class Sim_CFM_608
{
    // <legacy-play-requirements>
    internal static PlayReqSet PlayReqs { get; } = new(
        [new(ErrorType.REQ_TARGET_TO_PLAY), new(ErrorType.REQ_MINION_TARGET)],
        []);
    // </legacy-play-requirements>
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new DestroyMinionEffect(), new ChangeManaEffect(ManaOperation.Destroy, 1)],
    };
}
