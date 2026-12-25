using System.Collections;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class BasicTrainingIndicator
    {
        private static Button _button;
        private static Toggle _autoAdvanceToggle;
        private static Coroutine _updateColorCoroutine;

        [HarmonyPostfix, HarmonyPatch(typeof(ButtonShower), "Start")]
        private static void ButtonShower_Start_postfix(ButtonShower __instance)
        {
            _button = __instance.basicTraining;

            Plugin.OnOfflineProgressionComplete += delegate
            {
                _autoAdvanceToggle = Plugin.Character.allOffenseController.autoAdvance;

                if (_updateColorCoroutine != null)
                    __instance.StopCoroutine(_updateColorCoroutine);

                _updateColorCoroutine = __instance.StartCoroutine(UpdateColor());
            };

            __instance.basicTraining.gameObject.AddComponent<PointerHandlerComponent>()
                .OnPointerEnter(onPointerEnter)
                .OnPointerExit(onPointerExit);
        }

        private static IEnumerator UpdateColor()
        {
            var training = Plugin.Character.training;
            var purchases = Plugin.Character.purchases;
            var wait = new WaitForSeconds(0.1f);

            while (true)
            {
                var buttonOn = false;

                if (!purchases.hasAutoAdvance || !_autoAdvanceToggle.isOn)
                {
                    for (var x = 0; x < 5; x++)
                    {
                        if ((training.attackTraining[x] > (x + 1) * 5000 && training.attackTraining[x + 1] == 0)
                            || (training.defenseTraining[x] > (x + 1) * 5000 && training.defenseTraining[x + 1] == 0))
                        {
                            buttonOn = true;
                            break;
                        }
                    }
                }

                _button.image.color = buttonOn ? Plugin.ButtonColor_Yellow : Color.white;
                yield return wait;
            }
        }

        private static Coroutine _updateTooltipCoroutine;
        private static WaitForSeconds _delay = new WaitForSeconds(0.1f);

        private static void onPointerEnter(PointerEventData e)
        {
            if (_updateTooltipCoroutine != null)
                Plugin.EndCoroutine(_updateTooltipCoroutine);

            if (Plugin.Character.training.attackCaps.Sum() == 6
                && Plugin.Character.training.defenseCaps.Sum() == 6)
                return;

            _updateTooltipCoroutine = Plugin.BeginCoroutine(updateTooltip());
        }

        private static void onPointerExit(PointerEventData e)
        {
            if (_updateTooltipCoroutine != null)
                Plugin.EndCoroutine(_updateTooltipCoroutine);

            Plugin.HideTooltip();
        }

        private static IEnumerator updateTooltip()
        {
            var character = Plugin.Character;
            var training = Plugin.Character.training;

            while (true)
            {
                var totalAttack = training.attackEnergy.Sum();
                var totalAttackCaps = training.attackCaps.Sum();
                var totalDefense = training.defenseEnergy.Sum();
                var totalDefenseCaps = training.defenseCaps.Sum();

                var text = $"<b>Total Attack Energy/Cap:</b> {totalAttack} / {totalAttackCaps}"
                    + $"\n\n<b>Total Defense Energy/Cap:</b> {totalDefense} / {totalDefenseCaps}"
                    + $"\n\n<b>Total:</b> {totalAttack + totalDefense} / {totalAttackCaps + totalDefenseCaps}";

                Plugin.ShowTooltip(text);

                yield return _delay;
            }
        }
    }
}
