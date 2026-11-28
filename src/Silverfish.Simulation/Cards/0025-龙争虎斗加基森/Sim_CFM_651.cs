using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 纳迦海盗
// Naga Corsair
// 战吼：使你的武器获得+1攻击力。
// Battlecry: Give your weapon +1 Attack.
[CardSim("CFM_651")]
internal static class Sim_CFM_651
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [Sim_CFM_651e.Rule.ApplyToWeapon()],
    };
}
