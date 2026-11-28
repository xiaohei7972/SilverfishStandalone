using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 墨水大师索莉娅
// Inkmaster Solia
// 战吼：在本回合中，如果你的牌库里没有相同的牌，你所施放的下一个法术的法力值消耗为（0）点。
// Battlecry: If your deck has no duplicates, the next spell you cast this turn costs (0).
[CardSim("CFM_687")]
internal static class Sim_CFM_687
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new ConditionalEffect(new NoDuplicatesInDeckCondition(), [Sim_CFM_687e.Rule])],
    };
}
