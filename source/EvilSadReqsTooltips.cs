using System.Reflection;
using HarmonyLib;
using UnityEngine.EventSystems;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class EvilSadReqsTooltips
    {
        [HarmonyPrepare]
        private static void prep(MethodBase method)
        {
            if (method != null)
                return;

            Plugin.OnGameStart += delegate
            {
                var rebirth = Plugin.Character.rebirth;

                rebirth.evilDifficultyButton.gameObject
                    .AddComponent<PointerHandlerComponent>()
                    .OnPointerEnter(OpenEvilTooltip)
                    .OnPointerExit(CloseTooltip);

                rebirth.sadisticDifficultyButton.gameObject
                    .AddComponent<PointerHandlerComponent>()
                    .OnPointerEnter(OpenSadTooltip)
                    .OnPointerExit(CloseTooltip);
            };
        }

        private static void OpenEvilTooltip(PointerEventData e)
        {
            var character = Plugin.Character;
            var itopod = character.adventure.itopod;
            var itopodController = character.adventureController.itopod;
            var text = "<b>Requirements to jump to Evil:</b>";

            var highestBoss = character.stats.highestBoss;
            var color = highestBoss < 300 ? Plugin.TEXT_RED : "green";
            text += $"\n\n<color={color}><b> - Defeat boss 300 at least once</b> {highestBoss}/300</color>";

            var defeatedT6V4 = character.achievements.achievementComplete[151];
            color = defeatedT6V4 ? "green" : Plugin.TEXT_RED;
            text += $"\n\n<color={color}><b> - Defeat the BEAST v4 at least once</b></color>";

            var attackMulti = character.attackBoost * character.adventureController.itopod.totalStatBonus();
            color = attackMulti < 10000.0 ? Plugin.TEXT_RED : "green";
            text += $"\n\n<color={color}><b> - Attack Multiplier >= 1mil%:</b> {character.display(attackMulti * 100.0)}%</color>";

            var richJerks = character.attackBoost;
            var newbieMulti = itopod.perkLevel[4] >= 1 ? 2.0 : 1.0;
            var richPerks1 = 1.0 + (double)(itopod.perkLevel[5] * itopodController.effectPerLevel[5]);
            var richPerks2 = 1.0 + (double)(itopod.perkLevel[54] * itopodController.effectPerLevel[54]);
            text += $"\n      Rich Jerks (Attack): {richJerks * 100.0:#,##0}%"
                + $"\n      Newbie Stat Perk (4): {newbieMulti * 100.0:#,##0}%"
                + $"\n      Rich Perks I (5): {richPerks1 * 100.0:#,##0}%"
                + $"\n      Rich Perks II (54): {richPerks2 * 100.0:#,##0.#}%";

            Plugin.ShowTooltip(text);
        }

        private static void OpenSadTooltip(PointerEventData e)
        {
            var character = Plugin.Character;
            var text = "<b>Requirements to jump to Sadistic:</b>";

            var highestBoss = character.highestHardBoss;
            var color = highestBoss < 300 ? Plugin.TEXT_RED : "green";
            text += $"\n\n<color={color}><b> - Defeat boss 300 at least once</b> {highestBoss}/300</color>";

            var defeatedT9V4 = character.settings.exilev4Defeated;
            color = defeatedT9V4 ? "green" : Plugin.TEXT_RED;
            text += $"\n\n<color={color}><b> - Defeat The Exile v4 at least once</b></color>";

            Plugin.ShowTooltip(text);
        }

        private static void CloseTooltip(PointerEventData e)
        {
            Plugin.HideTooltip();
        }
    }
}
