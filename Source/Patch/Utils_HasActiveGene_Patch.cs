using HarmonyLib;
using ManTuoLuoAndroid.Defs;
using VanillaRacesExpandedHighmate;
using Verse;

namespace ManTuoLuoAndroid.Patch;

[HarmonyPatch(typeof(Utils), "HasActiveGene")]
public static class Utils_HasActiveGene_Patch
{
    [HarmonyPostfix]
    static bool Postfix(bool __result, Pawn pawn, GeneDef geneDef) =>
        __result || (pawn?.genes?.HasActiveAndroidGene(geneDef) ?? __result);
}
