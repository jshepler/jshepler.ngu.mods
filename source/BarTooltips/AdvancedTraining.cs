using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using jshepler.ngu.mods.CapCalculators;

namespace jshepler.ngu.mods.BarTooltips
{
    [HarmonyPatch]
    internal class AdvancedTraining
    {
        [HarmonyTranspiler, HarmonyPatch(typeof(AdvancedTrainingController), "bonusText")]
        private static IEnumerable<CodeInstruction> AdvancedTrainingController_bonusText_transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var cm = new CodeMatcher(instructions)
                .MatchForward(false, new CodeMatch(OpCodes.Ldstr, "##.0#"))
                .SetOperandAndAdvance("r")
                .MatchForward(false, new CodeMatch(OpCodes.Ldstr, "##.0#"))
                .SetOperandAndAdvance("r");

            return cm.InstructionEnumeration();
        }

        [HarmonyPostfix, HarmonyPatch(typeof(AdvancedTrainingController), "showTooltip")]
        private static void AdvancedTrainingController_showTooltip_postfix(AdvancedTrainingController __instance)
        {
            var id = __instance.id;
            var character = __instance.character;

            var currentLevel = character.advancedTraining.level[id];
            var energy = character.advancedTraining.energy[id];
            if (energy == 0)
                energy = character.totalCapEnergy();

            var message = string.Empty;
            var targetLevel = character.advancedTraining.levelTarget[id];
            if (targetLevel > currentLevel)
            {
                var secondsToTarget = (targetLevel - currentLevel) / 50.0;
                //var method3seconds = (targetLevel - currentLevel) / 50.0;

                if (character.wishes.wishes[190].level == 0)
                {
                    var currentProgress = character.advancedTraining.barProgress[id];
                    secondsToTarget = Calculators.AdvancedTrainingCalculators[id].TimeToTarget(currentLevel, targetLevel, energy, currentProgress);
                    //method3seconds = Calculators.AdvancedTrainingCalculators[id].method3(currentLevel, targetLevel, energy, currentProgress);
                }

                var ttt = Tooltips.BuildTimeToTargetText(secondsToTarget);//, method3seconds);
                message += $"\n{ttt}";
            }

            var overCappedDuration = 0f;
            var ppt = __instance.progressPerTick();

            if (ppt > 1)
            {
                var capLevel = Calculators.AdvancedTrainingCalculators[id].LevelFromResource(energy);

                overCappedDuration = (capLevel - currentLevel) / 50f;
            }

            var currentCap = Calculators.AdvancedTrainingCalculators[id].ResourceFromLevel(currentLevel + 1);
            var capMessage = Tooltips.BuildCurrentCapText(currentCap, overCappedDuration, ppt);
            message += $"\n\n{capMessage}";

            var bank = character.adventureController.itopod.totalBankedAdvTraining();
            if (bank > 0f)
                message += $"\n\n<b>Banked ({bank * 100f:0}%):</b> {character.display((long)(currentLevel * bank))}";

            if (!character.advancedTraining.transferredBankedLevels)
                message += $"\n\n<b>Incoming Banked:</b> {character.display(character.advancedTraining.bankedLevel[id])}";

            __instance.tooltip.showTooltip($"{LastTooltip.Message}{message}");
        }
    }
}
