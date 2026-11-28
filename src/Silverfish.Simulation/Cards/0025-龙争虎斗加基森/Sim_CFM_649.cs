using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 暗金教信使
// Kabal Courier
// 战吼： 发现一张法师、牧师或术士卡牌。
// Battlecry: Discover a Mage, Priest, or Warlock card.
[CardSim("CFM_649")]
internal static class Sim_CFM_649
{
    internal static CardRules Rules { get; } = new()
    {
        ChooseAfterPlay = new DiscoverCardChoice(new CardFilter { AllowedClassMask = CardMetadata.ClassBit(TAG_CLASS.MAGE) | CardMetadata.ClassBit(TAG_CLASS.PRIEST) | CardMetadata.ClassBit(TAG_CLASS.WARLOCK) }),
    };
}
