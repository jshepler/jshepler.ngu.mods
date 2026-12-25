using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class ShepsTheme
    {
        //[HarmonyPostfix, HarmonyPatch(typeof(UIThemeController), "Start")]
        private static void UIThemeController_Start_postfix(UIThemeController __instance)
        {
            var index = 0;
            var lastIndex = __instance.ui.Count - 1;

            Plugin.OnUpdate += (o, e) =>
            {
                var dir = 0;
                if (Input.GetKeyDown(KeyCode.UpArrow))
                    dir = -1;
                else if (Input.GetKeyDown(KeyCode.DownArrow))
                    dir = 1;
                else
                    dir = 0;

                if (dir == 0)
                    return;

                var image = __instance.ui[index].GetComponent<Image>();
                image.sprite = __instance.normalTheme[index];

                while (true)
                {
                    index += dir;
                    if (index == -1)
                        index = lastIndex;
                    else if (index == lastIndex + 1)
                        index = 0;

                    image = __instance.ui[index]?.GetComponent<Image>();
                    if (image != null)
                        break;
                }

                image.sprite = __instance.darkTheme[index];
                Plugin.LogInfo($"index: {index}");
            };
        }

        private static Color _blueOnGray = new Color(0.53f, 0.70f, 0.85f, 1f);
        private static Color _blueOnWhite = new Color32(101, 135, 163, 255);
        private static Color _lightGray = new Color32(192, 192, 192, 255);
        private static Color _white = new Color(1f, 1f, 1f, 1f);

        [HarmonyPostfix, HarmonyPatch(typeof(UIThemeController), "changeTheme")]
        private static void UIThemeController_changeTheme_postfix(int newID, UIThemeController __instance)
        {
            if (Options.Experimental.ShepsTheme.Value == false)
                return;

            var ui = __instance.ui;
            var color = (int i, Color c) => ui[i].GetComponent<Image>().color = c;
            var sprite = (int i) => ui[i].GetComponent<Image>().sprite = __instance.darkTheme[i];

            if (newID == 0)
            {
                // adventure
                color(63, _blueOnGray);
                sprite(64);
                sprite(65);

                // wandoos
                color(15, _lightGray);
                color(16, _lightGray);
                color(17, _lightGray);

                // rebirth
                color(84, _blueOnGray);
                sprite(85);
                sprite(86);
                sprite(87);
            }

            else
            {
                color(15, _white);
                color(16, _white);
                color(17, _white);
                color(63, _white);
                color(84, _white);
            }
        }
    }
}
