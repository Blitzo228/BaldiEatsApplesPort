using HarmonyLib;

namespace BaldiEatsApplesPort
{
    [HarmonyPatch]
    public static class NoSlapAndPraisePatch
    {
        private static System.Reflection.FieldInfo slapTotalField;
        private static System.Reflection.FieldInfo slapDistanceField;
        private static System.Reflection.FieldInfo nextSlapDistanceField;

        static NoSlapAndPraisePatch()
        {
            var baldiType = typeof(Baldi);
            slapTotalField = AccessTools.Field(baldiType, "slapTotal");
            slapDistanceField = AccessTools.Field(baldiType, "slapDistance");
            nextSlapDistanceField = AccessTools.Field(baldiType, "nextSlapDistance");
        }

        [HarmonyPatch(typeof(Baldi), "Praise")]
        [HarmonyPrefix]
        private static bool PrefixPraise() => false;

        [HarmonyPatch(typeof(Baldi), "PraiseAnimation")]
        [HarmonyPrefix]
        private static bool PrefixPraiseAnimation() => false;

        [HarmonyPatch(typeof(Baldi), "SlapNormal")]
        [HarmonyPrefix]
        private static bool PrefixSlapNormal() => false;

        [HarmonyPatch(typeof(Baldi), "SlapBreak")]
        [HarmonyPrefix]
        private static bool PrefixSlapBreak() => false;

        [HarmonyPatch(typeof(Baldi), "SlapBroken")]
        [HarmonyPrefix]
        private static bool PrefixSlapBroken() => false;

        [HarmonyPatch(typeof(Baldi), "SlapRumble")]
        [HarmonyPrefix]
        private static bool PrefixSlapRumble() => false;

        [HarmonyPatch(typeof(Baldi), "ResetSprite")]
        [HarmonyPrefix]
        private static bool PrefixResetSprite() => false;

        [HarmonyPatch(typeof(Baldi_Praise), "Enter")]
        [HarmonyPrefix]
        private static bool PrefixBaldiPraiseEnter() => false;

        [HarmonyPatch(typeof(Baldi), "Slap")]
        [HarmonyPrefix]
        private static bool PrefixSlap(Baldi __instance)
        {
            if (__instance.ec.NpcTimeScale == 0f)
                return false;

            float slapTotal = (float)slapTotalField.GetValue(__instance);
            float slapDistance = (float)slapDistanceField.GetValue(__instance);
            float nextSlapDistance = (float)nextSlapDistanceField.GetValue(__instance);

            slapTotal = 0f;
            slapDistance = nextSlapDistance;
            nextSlapDistance = 0f;

            slapTotalField.SetValue(__instance, slapTotal);
            slapDistanceField.SetValue(__instance, slapDistance);
            nextSlapDistanceField.SetValue(__instance, nextSlapDistance);

            float speed = slapDistance / (__instance.Delay * __instance.MovementPortion);
            __instance.Navigator.SetSpeed(speed);

            return false;
        }
    }
}