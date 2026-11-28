using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 渊狱惩击者
// Abyssal Enforcer
// 战吼：对所有其他角色造成3点伤害。
// Battlecry: Deal 3 damage to all other characters.
[CardSim("CFM_751")]
internal static class Sim_CFM_751
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new DamageEffect(DamageTarget.OtherCharacters, 3)],
    };
}
