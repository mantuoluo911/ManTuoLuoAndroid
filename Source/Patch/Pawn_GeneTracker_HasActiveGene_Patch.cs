using HarmonyLib;
using ManTuoLuoAndroid.Defs;
using RimWorld;
using Verse;

namespace ManTuoLuoAndroid.Patch
{

    [HarmonyPatch(typeof(Pawn_GeneTracker), "HasActiveGene")]
    public static class Pawn_GeneTracker_HasActiveGene_Patch
    {
        [HarmonyPostfix]
        static bool Postfix(bool __result, Pawn_GeneTracker __instance, GeneDef geneDef)
        {
            if (__result) return __result;
            return __instance.HasActiveAndroidGene(geneDef);
        }
    }

}
