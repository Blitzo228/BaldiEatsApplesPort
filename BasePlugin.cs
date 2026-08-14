using BepInEx;
using HarmonyLib;

namespace BaldiEatsApplesPort
{
    [BepInPlugin("blitzo.baldiplus.baldieatsapples", "Baldi Eat Infinite Apples", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            Harmony.CreateAndPatchAll(typeof(ApplePatch));
            Harmony.CreateAndPatchAll(typeof(NoSlapAndPraisePatch));
        }
    }
}