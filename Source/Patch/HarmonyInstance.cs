using Verse;
using HarmonyLib;
using System.Reflection;

namespace ManTuoLuoAndroid.Patch;

//Setting the Harmony instance
[StaticConstructorOnStartup]
public class Main
{
    static Main() => new Harmony("ManTuoLuo.ManTuoLuoAndroid").PatchAll(Assembly.GetExecutingAssembly());
}
