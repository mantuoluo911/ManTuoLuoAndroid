using RimWorld;
using System.Collections.Generic;
using Verse;
using VREAndroids;

namespace ManTuoLuoAndroid.Defs
{

    [StaticConstructorOnStartup]
    public static class GeneDefArray
    {
        // 极速数组缓存
        private static GeneDef[] androidGenes;
        private static int arrayLength;

        //白名单
        private static HashSet<GeneDef> whiteList = new();

        static GeneDefArray()
        {
            // 按照当前游戏中 GeneDef 的总数初始化数组大小
            androidGenes = new GeneDef[DefDatabase<GeneDef>.DefCount];
            arrayLength = androidGenes.Length;

            // 初始化白名单
            BuildWhiteList();

            // 字典转存数组
            BuildArray();
        }
        private static void BuildWhiteList()
        {
            foreach (var geneDefWhiteList in DefDatabase<GeneDefWhiteList>.AllDefs)
            {
                var geneDefNameList = geneDefWhiteList?.GeneDefNameList;
                if (geneDefNameList == null) continue;

                foreach (var geneDefName in geneDefNameList)
                {
                    // 通过defName获取GeneDef录入白名单
                    var geneDef = DefDatabase<GeneDef>.GetNamedSilentFail(geneDefName);
                    if (geneDef == null) continue;
                    whiteList.Add(geneDef);
                }
            }
            Log.Message($"[ManTuoLuoAndroid] GeneDef white list initialized with {whiteList.Count} entries.");
        }
        private static void BuildArray()
        {
            int validCount = 0;
            foreach (var (geneDef, cloneGeneDef) in GeneDefGenerator_ImpliedGeneDefs_Patch.originalGenesWithAndroidCounterparts)
            {
                // 【核心科技】：使用 def.index 作为数组的绝对下标
                if (geneDef == null || !whiteList.Contains(geneDef)) continue;
                var index = geneDef.index;
                if ( index >= arrayLength) continue;
                androidGenes[index] = cloneGeneDef;
                validCount++;
            }
            whiteList.Clear();
            Log.Message($"[ManTuoLuoAndroid] GeneDefArray initialized with {validCount} valid entries out of {arrayLength} total GeneDefs.");
        }
        public static bool HasActiveAndroidGene(this Pawn_GeneTracker instance, GeneDef geneDef)
        {
            // 直接通过数组下标访问，避免字典查找的开销
            if (geneDef == null || androidGenes == null || instance == null) return false;
            var index = geneDef.index;
            if (index >= arrayLength) return false;

            var cloneGene = androidGenes[index];
            if (cloneGene == null) return false;

            return instance.HasActiveGeneDummy(cloneGene);
        }
    }

}