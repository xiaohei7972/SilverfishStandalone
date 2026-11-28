using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 毒性污水软泥怪
// Toxic Sewer Ooze
// 战吼：使对手的武器失去1点耐久度。
// Battlecry: Remove 1 Durability from your opponent's weapon.
[CardSim("CFM_655")]
internal static class Sim_CFM_655
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new ModifyWeaponEffect(DurabilityDelta: -1, TargetWeapon: ConditionPlayer.Opponent)],
    };
}
