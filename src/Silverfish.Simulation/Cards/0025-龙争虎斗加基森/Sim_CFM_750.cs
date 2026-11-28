using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 唤魔者克鲁尔
// Krul the Unshackled
// 战吼：如果你的牌库里没有相同的牌，则召唤你手牌中的所有 恶魔。
// Battlecry: If your deck has no duplicates, summon all _Demons from your hand._
[CardSim("CFM_750")]
internal static class Sim_CFM_750
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new ConditionalEffect(new NoDuplicatesInDeckCondition(), [new SummonFromHandEffect(new CardFilter { MinionType = MinionType.Demon }, Count: 7)])],
    };
}
