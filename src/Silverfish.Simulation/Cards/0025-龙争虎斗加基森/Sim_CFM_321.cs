using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 污手街情报员
// Grimestreet Informant
// 战吼：发现一张 猎人、圣骑士或战士卡牌。
// Battlecry: Discover a Hunter, Paladin, or Warrior card.
[CardSim("CFM_321")]
internal static class Sim_CFM_321
{
    internal static CardRules Rules { get; } = new()
    {
        ChooseAfterPlay = new DiscoverCardChoice(new CardFilter { AllowedClassMask = CardMetadata.ClassBit(TAG_CLASS.HUNTER) | CardMetadata.ClassBit(TAG_CLASS.PALADIN) | CardMetadata.ClassBit(TAG_CLASS.WARRIOR) }),
    };
}
