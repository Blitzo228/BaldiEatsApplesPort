using HarmonyLib;
using UnityEngine;

namespace BaldiEatsApplesPort
{
    [HarmonyPatch(typeof(Baldi))]
    public static class ApplePatch
    {
        private static float soundTimer = 0f;
        private const float SOUND_INTERVAL = 0.5f;
        private static System.Reflection.FieldInfo animatorField;
        private static System.Reflection.FieldInfo tutorialModeField;

        static ApplePatch()
        {
            animatorField = AccessTools.Field(typeof(Baldi), "animator");
            tutorialModeField = AccessTools.Field(typeof(Baldi), "tutorialMode");
        }

        [HarmonyPatch("VirtualUpdate")]
        [HarmonyPostfix]
        private static void Postfix(Baldi __instance)
        {
            if (__instance.ec.NpcTimeScale == 0f)
                return;

            if (tutorialModeField != null && (bool)tutorialModeField.GetValue(__instance))
                return;

            if (__instance.Speed <= 0.01f)
            {
                soundTimer = 0f;
                return;
            }

            var anim = animatorField?.GetValue(__instance) as Animator;
            if (anim == null) return;

            var state = anim.GetCurrentAnimatorStateInfo(0);
            if (!state.IsName("BAL_AppleLoop"))
                anim.Play("BAL_AppleLoop", -1, 0f);

            soundTimer += Time.deltaTime;
            if (soundTimer >= SOUND_INTERVAL)
            {
                soundTimer = 0f;
                __instance.EatSound();
            }
        }
    }
}