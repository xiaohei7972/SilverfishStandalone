using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 邪火药水
// Felfire Potion
// 对所有角色造成$5点伤害。
// Deal $5 damage to all characters.
[CardSim("CFM_094")]
internal static class Sim_CFM_094
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new DamageEffect(DamageTarget.AllCharacters, 5)],
    };
}
