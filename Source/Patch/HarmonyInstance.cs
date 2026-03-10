using Verse;
using HarmonyLib;
using System.Reflection;

namespace ManTuoLuoAndroid.Patch
{

    //Setting the Harmony instance
    [StaticConstructorOnStartup]
    public class Main
    {
        static Main()
        {
            var harmony = new Harmony("ManTuoLuo.ManTuoLuoAndroid");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }

}
