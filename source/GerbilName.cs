using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class GerbilName
    {
        [HarmonyPatch, HarmonyPrepare]
        private static void prep(MethodBase method)
        {
            if (method != null)
                return;

            Plugin.OnGameStart += delegate
            {
                var name = Options.Gerbil.Name.Value;
                if (!string.IsNullOrWhiteSpace(name))
                    Plugin.Character.itemInfo.itemDesc[195] = $"You decided to name him <b>{name}</b>! c:";
            };
        }

        const string LEMMIWINKS = "Lemmiwinks";

        [HarmonyTranspiler, HarmonyPatch(typeof(Move69), "OnPointerEnter")]
        private static IEnumerable<CodeInstruction> Move69_OnPointerEnter_transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var name = Options.Gerbil.Name.Value;
            if (string.IsNullOrWhiteSpace(name))
                return instructions;

            foreach (var i in instructions)
            {
                if (i.opcode != OpCodes.Ldstr || i.operand == null)
                    continue;

                var s = (string)i.operand;
                if (!s.Contains(LEMMIWINKS))
                    continue;

                i.operand = s.Replace(LEMMIWINKS, name);
            }

            return instructions;
        }
    }
}
