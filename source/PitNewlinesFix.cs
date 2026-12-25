using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class PitNewlinesFix
    {
        [HarmonyTranspiler
            , HarmonyPatch(typeof(PitController), "tier1Reward")
            , HarmonyPatch(typeof(PitController), "tier2Reward")
            , HarmonyPatch(typeof(PitController), "tier3Reward")
            , HarmonyPatch(typeof(PitController), "tier4Reward")
            , HarmonyPatch(typeof(PitController), "tier5Reward")
            , HarmonyPatch(typeof(PitController), "tier6Reward")
            , HarmonyPatch(typeof(PitController), "tier7Reward")
            , HarmonyPatch(typeof(PitController), "tier8Reward")
            , HarmonyPatch(typeof(PitController), "tier9Reward")
            , HarmonyPatch(typeof(PitController), "tier10Reward")
            , HarmonyPatch(typeof(PitController), "tier11Reward")
            , HarmonyPatch(typeof(PitController), "tier12Reward")
            , HarmonyPatch(typeof(PitController), "tier13Reward")
            , HarmonyPatch(typeof(PitController), "tier14Reward")
            , HarmonyPatch(typeof(PitController), "tier15Reward")
            , HarmonyPatch(typeof(PitController), "tier16Reward")]
        private static IEnumerable<CodeInstruction> PitController_tierXReward_transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var cm = new CodeMatcher(instructions)
                .MatchForward(false, new CodeMatch(i => i.opcode == OpCodes.Ldstr && ((string)i.operand).EndsWith("\n\n")))
                .Repeat(m => m.Operand = ((string)m.Operand).TrimEnd('\n'));

            return cm.InstructionEnumeration();
        }
    }
}
