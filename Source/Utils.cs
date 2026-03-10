using HarmonyLib;
using RimWorld;
using System;
using System.Runtime.CompilerServices;
using Verse;

namespace ManTuoLuoAndroid
{

    // 获取纯净HasActiveGene原方法
    [HarmonyPatch(typeof(Pawn_GeneTracker), nameof(Pawn_GeneTracker.HasActiveGene))]
    public static class Pawn_GeneTracker_HasActiveGene_ReversePatch
    {
        [HarmonyReversePatch]
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool HasActiveGeneDummy(this Pawn_GeneTracker instance, GeneDef geneDef)
        {
            throw new InvalidOperationException("这里本该执行Pawn_GeneTracker.HasActiveGene");
        }
    }

}
