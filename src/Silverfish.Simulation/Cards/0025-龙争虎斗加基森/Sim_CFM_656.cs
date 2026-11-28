using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 街头调查员
// Streetwise Investigator
// 战吼：使所有敌方随从失去潜行。
// Battlecry: Enemy minions lose Stealth.
[CardSim("CFM_656")]
internal static class Sim_CFM_656
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new RemoveAllStealthEffect(OpponentOnly: true)],
    };
}
