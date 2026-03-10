using HarmonyLib;
using ManTuoLuoAndroid.Defs;
using Verse;

namespace ManTuoLuoAndroid.Patch
{

    [HarmonyPatch("VanillaRacesExpandedHighmate.Utils", "HasActiveGene")]
    public static class Utils_HasActiveGene_Patch
    {
        [HarmonyPostfix]
        static bool Postfix(bool __result, Pawn pawn, GeneDef geneDef)
        {
            if (__result) return __result;
            return pawn?.genes?.HasActiveAndroidGene(geneDef) ?? __result;
        }
    }

}
