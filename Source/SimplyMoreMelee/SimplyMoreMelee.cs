using System.Reflection;
using HarmonyLib;
using Verse;

namespace SimplyMoreMelee;

[StaticConstructorOnStartup]
public static class SimplyMoreMelee
{
    static SimplyMoreMelee()
    {
        new Harmony("Mlie.SimplyMoreMelee").PatchAll(Assembly.GetExecutingAssembly());
    }
}