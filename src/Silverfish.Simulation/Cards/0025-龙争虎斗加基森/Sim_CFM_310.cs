using Silverfish.Domain;
using Silverfish.Domain.Client;
using Silverfish.Simulation.Cards.Enchantments;

namespace Silverfish.Simulation.Cards;

// 神奇四鱼
// Call in the Finishers
// 召唤四个1/1的鱼人。
// Summon four 1/1 Murlocs.
[CardSim("CFM_310")]
internal static class Sim_CFM_310
{
    // <legacy-play-requirements>
    internal static PlayReqSet PlayReqs { get; } = new(
        [new(ErrorType.REQ_NUM_MINION_SLOTS, 1)],
        []);
    // </legacy-play-requirements>
    internal static CardRules Rules { get; } = new()
    {
        OnPlay = [new SummonEffect("CFM_310t", SummonPlacement.Default), new SummonEffect("CFM_310t", SummonPlacement.Default), new SummonEffect("CFM_310t", SummonPlacement.Default), new SummonEffect("CFM_310t", SummonPlacement.Default)],
    };
}
