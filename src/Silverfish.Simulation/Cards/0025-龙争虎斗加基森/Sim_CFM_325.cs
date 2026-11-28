using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 蹩脚海盗
// Small-Time Buccaneer
// 如果你装备着武器，本随从拥有 +2攻击力。
// Has +2 Attack while you have a weapon equipped.
[CardSim("CFM_325")]
internal static class Sim_CFM_325
{
    internal static CardRules Rules { get; } = new()
    {
        Auras = [Sim_CFM_325e.Rule.GrantTo(AuraRecipients.Self, AuraCondition.WhileWeaponEquipped)],
    };
}
