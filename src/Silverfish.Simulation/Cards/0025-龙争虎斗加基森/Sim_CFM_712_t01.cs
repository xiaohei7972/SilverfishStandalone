using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 青玉魔像
// Jade Golem
// 无卡面描述。
// No card text.
[CardSim("CFM_712_t01")]
internal static class Sim_CFM_712_t01
{
    internal static System.Collections.Immutable.ImmutableArray<string> TemplateIds { get; } = ["CFM_712_t01", "CFM_712_t04", "CFM_712_t07", "CFM_712_t20"];
    internal static CardRules Rules { get; } = new()
    {
    };
}
