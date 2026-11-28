using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 玉莲帮密探
// Lotus Agents
// 战吼：发现一张德鲁伊、潜行者或萨满祭司卡牌。
// Battlecry: Discover a Druid, Rogue, or Shaman card.
[CardSim("CFM_852")]
internal static class Sim_CFM_852
{
    internal static CardRules Rules { get; } = new()
    {
        ChooseAfterPlay = new DiscoverCardChoice(new CardFilter { AllowedClassMask = CardMetadata.ClassBit(TAG_CLASS.DRUID) | CardMetadata.ClassBit(TAG_CLASS.ROGUE) | CardMetadata.ClassBit(TAG_CLASS.SHAMAN) }),
    };
}
