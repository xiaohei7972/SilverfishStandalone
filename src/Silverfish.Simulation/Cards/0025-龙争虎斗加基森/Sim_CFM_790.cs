using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 卑劣的脏鼠
// Dirty Rat
// 嘲讽。战吼：&使你的对手随机从手牌中召唤一个随从。
// Taunt Battlecry:& Your opponent summons a random minion from their hand.
[CardSim("CFM_790")]
internal static class Sim_CFM_790
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new SummonFromHandEffect(Recipient: CardRecipient.Opponent)],
    };
}
