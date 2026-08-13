using BepInEx;
using HarmonyLib;
using Peak;

namespace FogBegone;

[BepInAutoPlugin("dev.ambershadow.fogbegone", "Fog Begone", "1.0.0")]
[HarmonyPatch]
public partial class FogBegonePlugin : BaseUnityPlugin
{
    void Awake()
    {
        new Harmony(Id).PatchAll();
    }

    [HarmonyPatch(typeof(FogShaderParams), nameof(FogShaderParams.Start)), HarmonyPostfix]
    public static void OnFogInit(FogShaderParams __instance)
    {
        __instance.gameObject.SetActive(false);
    }
    
    [HarmonyPatch(typeof(StatusFieldGloom), nameof(StatusFieldGloom.Update)), HarmonyPostfix]
    public static void OnStatusInit(StatusFieldGloom __instance)
    {
        __instance.gameObject.SetActive(false);
    }
}