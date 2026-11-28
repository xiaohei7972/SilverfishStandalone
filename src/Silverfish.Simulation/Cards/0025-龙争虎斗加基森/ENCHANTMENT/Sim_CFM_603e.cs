using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards.Enchantments;

// 疯狂药水
// Madness Potion
// 在本回合中，本随从的控制权发生了变化。
// This minion has switched controllers this turn.
internal static class Sim_CFM_603e
{
    internal static StatEnchantmentRule Rule { get; } =
        new("CFM_603e", null, EnchantmentDuration.CurrentTurn)
        {
            GrantedTag = GAME_TAG.CONTROLLER,
            OnRemoved =
            [
                new(EnchantmentRemovalReason.Expired, [new TakeControlEffect(EffectTarget.TriggerSubject, ReturnToSourceOpponent: true)]),
                new(EnchantmentRemovalReason.Silenced, [new TakeControlEffect(EffectTarget.TriggerSubject, ReturnToSourceOpponent: true)])
            ]
        };
}
