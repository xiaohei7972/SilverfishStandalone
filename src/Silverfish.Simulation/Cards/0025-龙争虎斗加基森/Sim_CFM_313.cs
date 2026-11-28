using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 先到先得
// Finders Keepers
// 发现一张具有过载的牌。 过载： （1）
// Discover a card with_Overload. Overload: (1)
[CardSim("CFM_313")]
internal static class Sim_CFM_313
{
    internal static CardRules Rules { get; } = new()
    {
        ChooseAfterPlay = new DiscoverCardChoice(new CardFilter { HasOverload = true }),
    };
}
