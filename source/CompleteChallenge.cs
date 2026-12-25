using HarmonyLib;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class CompleteChallenge
    {
        [HarmonyPrefix, HarmonyPatch(typeof(AllChallengesController), "startQuitChallenge")]
        private static bool AllChallengesController_startQuitChallenge_prefix(AllChallengesController __instance)
        {
            if (!Plugin.ShiftIsDown)
                return true;

            var challs = __instance.character.challenges;

            if (challs.basicChallenge.inChallenge)
                __instance.basicChallenge.complete();

            else if (challs.noAugsChallenge.inChallenge)
                __instance.noAugsChallenge.complete();

            else if (challs.hour24Challenge.inChallenge)
                __instance.hour24Challenge.complete();

            else if (challs.levelChallenge10k.inChallenge)
                __instance.level100Challenge.complete();

            else if (challs.noEquipmentChallenge.inChallenge)
                __instance.noEquipmentChallenge.complete();

            else if (challs.trollChallenge.inChallenge)
                Traverse.Create(__instance.trollChallenge).Method("complete").GetValue();

            else if (challs.noRebirthChallenge.inChallenge)
                __instance.noRebirthChallenge.complete();

            else if (challs.laserSwordChallenge.inChallenge)
                __instance.laserSwordChallenge.complete();

            else if (challs.nguChallenge.inChallenge)
                Traverse.Create(__instance.NGUChallenge).Method("complete").GetValue();

            else if (challs.timeMachineChallenge.inChallenge)
                Traverse.Create(__instance.timeMachineChallenge).Method("complete").GetValue();

            else if (challs.blindChallenge.inChallenge)
                Traverse.Create(__instance.blindChallenge).Method("complete").GetValue();

            else
                return true;

            return false;
        }
    }
}
