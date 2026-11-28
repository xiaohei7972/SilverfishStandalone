using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 强能奥术飞弹
// Greater Arcane Missiles
// 随机对敌人发射三枚飞弹，每枚飞弹造成$3点伤害。
// Shoot three missiles at random enemies that deal $3 damage each.
[CardSim("CFM_623")]
internal static class Sim_CFM_623
{
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new RandomDamageEffect(RandomCharacterPool.EnemyCharacters, 3, 3)],
    };
}
