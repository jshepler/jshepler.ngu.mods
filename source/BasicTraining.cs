using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class BasicTraining
    {
        // game bug, checking if a skill is locked uses: attackTraining[id - 1] <= id * 5000
        // should be < instead of <=
        //
        // the IL generated for <= is a little weird because there isn't a compare <=, it does:
        //  CGT - compares 2 values, if first value is greater, the result is 1 else 0
        //  then compares that result with 0, using CEQ (compare if equal), the result is 1 if they are the same
        // so basically, CGT will have a 0 if value1 <= value2, and the CEQ with 0 to invert it (i.e. !(>=) )
        //
        // the fix is to change CGT to CLT and remove the subsequent CEQ with 0
        [HarmonyTranspiler, HarmonyPatch(typeof(DefenseTraining), "locked"), HarmonyPatch(typeof(OffenseTraining), "locked")]
        private static IEnumerable<CodeInstruction> locked_transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var cm = new CodeMatcher(instructions)
                .MatchForward(false, new CodeMatch(OpCodes.Cgt))
                .SetOpcodeAndAdvance(OpCodes.Clt)
                .RemoveInstructions(2);

            return cm.InstructionEnumeration();
        }

        [HarmonyPrefix, HarmonyPatch(typeof(OffenseTraining), "cap", new Type[0])]
        private static bool OffenseTraining_cap_prefix(OffenseTraining __instance)
        {
            if (!Plugin.Character.settings.syncTraining)
                return true;

            var id = __instance.id;
            
            CapPair(id);
            __instance.updateText();
            __instance.character.allDefenseController.trains[id].updateText();

            return false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(DefenseTraining), "cap", new Type[0])]
        private static bool DefenseTraining_cap_prefix(DefenseTraining __instance)
        {
            if (!Plugin.Character.settings.syncTraining)
                return true;

            var id = __instance.id;

            CapPair(id);
            __instance.updateText();
            __instance.character.allOffenseController.trains[id].updateText();

            return false;
        }

        private static void CapPair(int id)
        {
            var attackEnergy = Plugin.Character.training.attackEnergy;
            var attackCaps = Plugin.Character.training.attackCaps;
            var defenseEnergy = Plugin.Character.training.defenseEnergy;
            var defenseCaps = Plugin.Character.training.defenseCaps;

            Plugin.Character.idleEnergy += attackEnergy[id] + defenseEnergy[id];

            if (Plugin.Character.idleEnergy >= attackCaps[id] + defenseCaps[id])
            {
                attackEnergy[id] = attackCaps[id];
                defenseEnergy[id] = defenseCaps[id];
            }
            else
            {
                var half = (float)(Plugin.Character.idleEnergy / 2);
                attackEnergy[id] = Mathf.CeilToInt(attackCaps[id] / (float)Mathf.CeilToInt(attackCaps[id] / half));
                defenseEnergy[id] = Mathf.CeilToInt(defenseCaps[id] / (float)Mathf.CeilToInt(defenseCaps[id] / half));
            }

            Plugin.Character.idleEnergy -= attackEnergy[id] + defenseEnergy[id];
        }

        [HarmonyPrefix, HarmonyPatch(typeof(OffenseTraining), "addSum")]
        private static bool OffenseTraining_addSum_prefix(OffenseTraining __instance)
        {
            var c = __instance.character;

            if (c.settings.syncTraining)
                CapAllBasicTraining(c);
            else
                CapAllOffsenseBasicTraining(c);

            return false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(DefenseTraining), "addSum")]
        private static bool DefenseTraining_addSum_prefix(OffenseTraining __instance)
        {
            var c = __instance.character;

            if (c.settings.syncTraining)
                CapAllBasicTraining(c);
            else
                CapAllDefenseBasicTraining(c);

            return false;
        }

        private static void CapAllOffsenseBasicTraining(Character character)
        {
            var offenseAmount = CalcAmountToAddOffense(character.training);
            character.allOffenseController.trains[0].addEnergy(offenseAmount);
        }

        private static void CapAllDefenseBasicTraining(Character character)
        {
            var defenseAmount = CalcAmountToAddDefense(character.training);
            character.allDefenseController.trains[0].addEnergy(defenseAmount);
        }

        private static void CapAllBasicTraining(Character character)
        {
            var offenseAmount = CalcAmountToAddOffense(character.training);
            var defenseAmount = CalcAmountToAddDefense(character.training);

            if (character.idleEnergy < (offenseAmount + defenseAmount))
            {
                offenseAmount = defenseAmount = character.idleEnergy / 2;
            }

            character.allOffenseController.trains[0].addEnergy(offenseAmount);
            character.allDefenseController.trains[0].addEnergy(defenseAmount);
        }

        private static long CalcAmountToAddOffense(Training training)
        {
            var amount = 0L;
            for (var x = 0; x < training.attackCaps.Length; x++)
            {
                amount += (training.attackCaps[x] - training.attackEnergy[x]);
            }

            return amount;
        }

        private static long CalcAmountToAddDefense(Training training)
        {
            var amount = 0L;
            for (var x = 0; x < training.attackCaps.Length; x++)
            {
                amount += (training.defenseCaps[x] - training.defenseEnergy[x]);
            }

            return amount;
        }
    }
}
