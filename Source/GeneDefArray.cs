using ManTuoLuoAndroid.Defs;
using RimWorld;
using System.Collections.Generic;
using Verse;
using VREAndroids;

namespace ManTuoLuoAndroid;

[StaticConstructorOnStartup]
public static class GeneDefArray
{
    // 极速数组缓存
    private static readonly GeneDef[] _androidGenes;

    static GeneDefArray()
    {
        if (DefDatabase<GeneDefWhiteList>.AllDefs is not { } geneDefWhiteLists) return;

        // 自动检测所有 GeneDefWhiteList 并将其内容加载到白名单中
        HashSet<GeneDef> whiteList = new();
        foreach (var geneDefWhiteList in geneDefWhiteLists)
        {
            if (geneDefWhiteList?.GeneDefNameList is not { } geneDefNameList) continue;

            foreach (var geneDefName in geneDefNameList)
            {
                // 通过defName获取GeneDef录入白名单
                if (DefDatabase<GeneDef>.GetNamedSilentFail(geneDefName) is { } geneDef)
                    whiteList.Add(geneDef);
            }
        }
        Log.Message($"[ManTuoLuoAndroid] GeneDef white list initialized with {whiteList.Count} entries.");

        // 按照当前游戏中 GeneDef 的总数初始化数组大小
        _androidGenes = new GeneDef[DefDatabase<GeneDef>.DefCount];

        // 以存在于白名单中的原始基因的 index 为索引，将对应的安卓版本从 VREA 字典存入数组
        int validCount = 0;
        int arrayLength = _androidGenes.Length;
        foreach (var (geneDef, cloneGeneDef) in GeneDefGenerator_ImpliedGeneDefs_Patch.originalGenesWithAndroidCounterparts)
        {
            // 【核心科技】：使用 def.index 作为数组的绝对下标
            if (geneDef is null || !whiteList.Contains(geneDef)) continue;
            ushort index = geneDef.index;
            if (index >= arrayLength) continue;
            _androidGenes[index] = cloneGeneDef;
            validCount++;
        }
        Log.Message($"[ManTuoLuoAndroid] GeneDefArray initialized with {validCount} valid entries out of {arrayLength} total GeneDefs.");
    }

    /// <summary>
    /// 检查目标基因是否在白名单中，且有对应的安卓版本（前半为隐性前提）
    /// </summary>
    public static bool HasActiveAndroidGene(this Pawn_GeneTracker instance, GeneDef geneDef)
    {
        // 直接通过数组下标访问，避免字典查找的开销
        if (geneDef is null || instance is null) return false;

        ushort index = geneDef.index;
        if (index >= _androidGenes.Length) return false;
        if (_androidGenes[index] is not { } cloneGene) return false;

        return instance.HasActiveGeneDummy(cloneGene);
    }
}