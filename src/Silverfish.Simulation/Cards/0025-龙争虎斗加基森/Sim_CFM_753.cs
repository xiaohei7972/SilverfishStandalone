using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 污手街供货商
// Grimestreet Outfitter
// 战吼：&使你手牌中的所有随从牌获得+1/+1。
// Battlecry:& Give all minions in your hand +1/+1.
[CardSim("CFM_753")]
internal static class Sim_CFM_753
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [Sim_CFM_753e.Rule.ApplyTo(StatTarget.FriendlyHand, new CardFilter { Kind = EntityKind.Minion })],
    };
}
