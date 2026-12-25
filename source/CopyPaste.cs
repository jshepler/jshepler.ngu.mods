using System;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class CopyPaste
    {
        [HarmonyPostfix, HarmonyPatch(typeof(WishesController), "Start")]
        private static void WishesController_Start_postfix(WishesController __instance)
        {
            Wish copiedWish = null;

            Plugin.OnUpdate += (o, e) =>
            {
                if (!Plugin.Character.InMenu(Menu.Wishes))
                    return;

                if (Input.GetKeyDown(KeyCode.C) && Plugin.ControlIsDown)
                {
                    copiedWish = Plugin.Character.wishes.wishes[__instance.curSelectedWish];
                    Plugin.ShowOverrideNotification("wish resource allocations copied", 1);
                }

                if (Input.GetKeyDown(KeyCode.V) && Plugin.ControlIsDown)
                {
                    if (copiedWish == null)
                        return;

                    var character = Plugin.Character;
                    var id = __instance.curSelectedWish;
                    var wish = character.wishes.wishes[id];

                    var maxSlots = Plugin.Character.wishesController.curWishSlots();
                    var slotted = Wishes.PartiallyRunningWishes;
                    if (slotted.Count() >= maxSlots && !slotted.Any(w => w.Id == id))
                        return;

                    character.idleEnergy += wish.energy;
                    var amount = Math.Min(copiedWish.energy, character.idleEnergy);
                    character.idleEnergy -= amount;
                    wish.energy = amount;

                    var magic = character.magic;
                    magic.idleMagic += wish.magic;
                    amount = Math.Min(magic.idleMagic, copiedWish.magic);
                    magic.idleMagic -= amount;
                    wish.magic = amount;

                    var res3 = character.res3;
                    res3.idleRes3 += wish.res3;
                    amount = Math.Min(res3.idleRes3, copiedWish.res3);
                    res3.idleRes3 -= amount;
                    wish.res3 = amount;

                    __instance.updateEnergyPodText();
                    __instance.updateMagicPodText();
                    __instance.updateRes3PodText();
                    __instance.updatebyID(id);
                    __instance.updateWishSlotText();
                }
            };
        }
    }
}
