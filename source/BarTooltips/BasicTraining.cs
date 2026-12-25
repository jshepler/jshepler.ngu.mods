using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using UnityEngine;

namespace jshepler.ngu.mods.BarTooltips
{
    [HarmonyPatch]
    internal class BasicTraining
    {
        private static int _showTooltipId = -1;
        private static HoverTooltip _tooltip = null;
        private static Coroutine _showTooltip = null;
        private const string BT_ATK = "Levels gained in this Attack skill will decrease the amount of Energy needed to cap leveling speed upon Rebirth.";
        private const string BT_DEF = "Levels gained in this Defense skill will decrease the amount of Energy needed to cap leveling speed upon Rebirth.";

        [HarmonyPostfix, HarmonyPatch(typeof(OffenseTraining), "Start")]
        private static void OffenseTraining_Start_postfix(OffenseTraining __instance)
        {
            _tooltip = __instance.tooltip;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(OffenseTraining), "OnPointerEnter")]
        private static bool OffenseTraining_OnPointerEnter_prefix(OffenseTraining __instance)
        {
            if (_showTooltip != null)
                Plugin.Character.StopCoroutine(_showTooltip);

            _showTooltipId = __instance.id;
            _showTooltip = Plugin.Character.StartCoroutine(ShowTooltip());

            return false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(DefenseTraining), "OnPointerEnter")]
        private static bool DefenseTraining_OnPointerEnter_prefix(DefenseTraining __instance)
        {
            if (_showTooltip != null)
                Plugin.Character.StopCoroutine(_showTooltip);

            _showTooltipId = __instance.id + 6;
            _showTooltip = Plugin.Character.StartCoroutine(ShowTooltip());

            return false;
        }

        [HarmonyPrefix
            , HarmonyPatch(typeof(OffenseTraining), "OnPointerExit")
            , HarmonyPatch(typeof(DefenseTraining), "OnPointerExit")]
        private static bool OffenseTraining_OnPointerExit_prefix()
        {
            _tooltip.hideTooltip();
            _showTooltipId = -1;

            if (_showTooltip != null)
                Plugin.Character.StopCoroutine(_showTooltip);

            return false;
        }

        private static IEnumerator ShowTooltip()
        {
            var wait = new WaitForSeconds(.1f);

            while (_showTooltipId >= 0)
            {
                var str = _showTooltipId > 5 ? BuildDefenseTooltip(_showTooltipId - 6) : BuildOffenseTooltip(_showTooltipId);
                _tooltip.showTooltip(str);

                yield return wait;// new WaitForSeconds(.1f);
            }
        }

        // modeled on OffenseTraining.OnPointerEnter()
        private static string BuildOffenseTooltip(int id)
        {
            var character = Plugin.Character;
            var curLevel = character.training.attackTraining[id];
            var curCap = character.training.attackCaps[id];
            var maxReduction = curCap / 10 + 1;
            var capReduction = 0L;
            var minLevel = 500 * id;

            capReduction = (long)(1f + Mathf.Pow(curLevel - minLevel, 1.2f) / 500f * (curCap / 1000f));
            if (capReduction < 1)
                capReduction = 1;

            if (curCap - maxReduction < 1)
                maxReduction = curCap - 1;

            if (capReduction > maxReduction)
                capReduction = maxReduction;

            // L = ((((r-1)/(c/1000))*500)^(1/1.2))+(500*i), thanks JC
            var maxReductionLevel = maxReduction <= 1 ? 0L : (long)(Mathf.Pow((maxReduction - 1f) / (curCap / 1000f) * 500f, 1f / 1.2f) + (500f * id));
            var levelsLeftToMaxReductionLevel = curLevel >= maxReductionLevel ? 0 : maxReductionLevel - curLevel;

            var attackEnergy = character.training.attackEnergy[id];
            var ppt = attackEnergy == 0 ? 0f : (float)attackEnergy / curCap;
            var tpb = ppt == 0 ? 0 : Mathf.CeilToInt(1 / ppt);
            var ticksToMaxReductionLevel = levelsLeftToMaxReductionLevel * tpb;
            var secondsToMaxReductionLevel = ticksToMaxReductionLevel / 50f;

            var levelsLeftToMinLevel = curLevel >= minLevel ? 0 : minLevel - curLevel;
            var ticksToMinLevel = levelsLeftToMinLevel * tpb;
            var secondsLeftToMinLevel = ticksToMinLevel / 50f;

            var capAfterRB = curCap - capReduction;
            var maxCapAfterRB = curCap - maxReduction;
            var color = capAfterRB == maxCapAfterRB ? "green" : "red";

            var text = BT_ATK
                + $"\n\nBase Attack received per level: {character.display(character.training.trainFactor[id])}"
                + $"\n\n<b>Current Speed Cap:</b> {curCap}"
                + $"\n<b>   ... after rebirth:</b> <color={color}>{capAfterRB} / {maxCapAfterRB}</color>";

            if (id > 0)
            {
                text += $"\n\n<b>Min level:</b> {minLevel}"
                    + $"\n<b>   ... time remaining:</b> {NumberOutput.timeOutput(secondsLeftToMinLevel)}";
            }

            text += $"\n\n<b>Max reduction at level:</b> {maxReductionLevel}"
                + $"\n<b>   ... time remaining:</b> {NumberOutput.timeOutput(secondsToMaxReductionLevel)}";

            if (id > 0 && character.training.attackTraining[id - 1] < id * 5000)
            {
                var levelsLeftToUnlock = (id * 5000) - character.training.attackTraining[id - 1];
                var prev_attackEnergy = character.training.attackEnergy[id - 1];
                var prev_curCap = character.training.attackCaps[id - 1];
                var prev_ppt = prev_attackEnergy == 0 ? 0f : (float)prev_attackEnergy / prev_curCap;
                var prev_tpb = prev_ppt == 0 ? 0 : Mathf.CeilToInt(1 / prev_ppt);
                var ticksToUnlock = levelsLeftToUnlock * prev_tpb;
                var secondsToUnlock = ticksToUnlock / 50f;
                text += $"\n\n<b>Time until unlocked:</b> {NumberOutput.timeOutput(secondsToUnlock)}";
            }

            text += $"\n\n<b>% Allocated:</b> {ppt * 100f}%"
                + $"\n   (ppt: {ppt:0.0000000} = {tpb}t/bar)";

            return text;
        }

        private static string BuildDefenseTooltip(int id)
        {
            var character = Plugin.Character;
            var curLevel = character.training.defenseTraining[id];
            var curCap = character.training.defenseCaps[id];
            var maxReduction = curCap / 10 + 1;
            var capReduction = 0L;
            var minLevel = 500 * id;

            capReduction = (long)(1f + Mathf.Pow(curLevel - minLevel, 1.2f) / 500f * (curCap / 1000f));
            if (capReduction < 1)
                capReduction = 1;

            if (curCap - maxReduction < 1)
                maxReduction = curCap - 1;

            if (capReduction > maxReduction)
                capReduction = maxReduction;

            var maxReductionLevel = maxReduction <= 1 ? 0L : (long)(Mathf.Pow((maxReduction - 1f) / (curCap / 1000f) * 500f, 1f / 1.2f) + (500f * id));
            var levelsLeftToMaxReductionLevel = curLevel >= maxReductionLevel ? 0 : maxReductionLevel - curLevel;

            var defenseEnergy = character.training.defenseEnergy[id];
            var ppt = defenseEnergy == 0 ? 0f : (float)defenseEnergy / curCap;
            var tpb = ppt == 0 ? 0 : Mathf.CeilToInt(1 / ppt);
            var ticksToMaxReductionLevel = levelsLeftToMaxReductionLevel * tpb;
            var secondsToMaxReductionLevel = ticksToMaxReductionLevel / 50f;

            var levelsLeftToMinLevel = curLevel >= minLevel ? 0 : minLevel - curLevel;
            var ticksToMinLevel = levelsLeftToMinLevel * tpb;
            var secondsLeftToMinLevel = ticksToMinLevel / 50f;

            var capAfterRB = curCap - capReduction;
            var maxCapAfterRB = curCap - maxReduction;
            var color = capAfterRB == maxCapAfterRB ? "green" : "red";

            var text = BT_DEF
                + $"\n\nBase Defense received per level: {character.display(character.training.trainFactor[id])}"
                + $"\n\n<b>Current Speed Cap:</b> {curCap}"
                + $"\n<b>   ... after rebirth:</b> <color={color}>{capAfterRB} / {maxCapAfterRB}</color>";

            if (id > 0)
            {
                text += $"\n\n<b>Min level:</b> {minLevel}"
                    + $"\n<b>   ... time remaining:</b> {NumberOutput.timeOutput(secondsLeftToMinLevel)}";
            }

            text += $"\n\n<b>Max reduction at level:</b> {maxReductionLevel}"
                + $"\n<b>   ... time remaining:</b> {NumberOutput.timeOutput(secondsToMaxReductionLevel)}";

            if (id > 0 && character.training.defenseTraining[id - 1] < id * 5000)
            {
                var levelsLeftToUnlock = (id * 5000) - character.training.defenseTraining[id - 1];
                var prev_defenseEnergy = character.training.defenseEnergy[id - 1];
                var prev_curCap = character.training.defenseCaps[id - 1];
                var prev_ppt = prev_defenseEnergy == 0 ? 0f : (float)prev_defenseEnergy / prev_curCap;
                var prev_tpb = prev_ppt == 0 ? 0 : Mathf.CeilToInt(1 / prev_ppt);
                var ticksToUnlock = levelsLeftToUnlock * prev_tpb;
                var secondsToUnlock = ticksToUnlock / 50f;
                text += $"\n\n<b>Time until unlocked:</b> {NumberOutput.timeOutput(secondsToUnlock)}";
            }

            text += $"\n\n<b>% Allocated:</b> {ppt * 100f}%"
                + $"\n   (ppt: {ppt:0.0000000} = {tpb}t/bar)";

            return text;
        }
    }
}
