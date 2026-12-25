using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace jshepler.ngu.mods
{
    // using q/w/e instead of a when boosting an item to only use power/tough/special boosts

    [HarmonyPatch]
    internal class SelectiveBoosting
    {
        private static int _allowBoosts = -1;

        [HarmonyPostfix, HarmonyPatch(typeof(ItemController), "Update")]
        private static void ItemController_Update_postfix(ItemController __instance)
        {
            var character = __instance.character;
            if (!character.settings.simpleInvShortcuts || !__instance.hovered || __instance.inventoryController.midDrag)
                return;

            var id = __instance.id;
            if (!character.inventory.inventory[id].isEquipment())
                return;

            HoverBoost(id);
        }

        [HarmonyPostfix, HarmonyPatch(typeof(LoadoutController), "Update")]
        private static void LoadoutController_Update_postfix(LoadoutController __instance)
        {
            var character = __instance.character;
            if (!character.settings.simpleInvShortcuts || !__instance.hovered || __instance.inventoryController.midDrag)
                return;

            var id = __instance.id;
            if ((id > -1 || id < -6) && (id < 10000 || id >= 100000) && (id < 1000000 || id >= 2000000))
                return;

            HoverBoost(id);
        }

        private static void HoverBoost(int id)
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                _allowBoosts = 0;
                Plugin.Character.inventoryController.applyAllBoosts(id);
            }

            else if (Input.GetKeyDown(KeyCode.W))
            {
                _allowBoosts = 1;
                Plugin.Character.inventoryController.applyAllBoosts(id);
            }

            else if (Input.GetKeyDown(KeyCode.E))
            {
                _allowBoosts = 2;
                Plugin.Character.inventoryController.applyAllBoosts(id);
            }

            _allowBoosts = -1;
        }

        [HarmonyPostfix, HarmonyPatch(typeof(ItemController), "OnPointerClick")]
        private static void ItemController_OnPointerClick_postfix(ItemController __instance)
        {
            var id = __instance.id;
            var character = __instance.character;
            var item = character.inventory.inventory[id];

            if (item == null || item.id == 0 || !item.isEquipment() || __instance.inventoryController.midDrag)
                return;

            ClickBoost(id);
        }

        [HarmonyPostfix, HarmonyPatch(typeof(LoadoutController), "OnPointerClick")]
        private static void LoadoutController_OnPointerClick_postfix(LoadoutController __instance)
        {
            var id = __instance.id;
            if ((id > -1 || id < -6) && (id < 10000 || id >= 100000) && (id < 1000000 || id >= 2000000))
                return;

            if (__instance.inventoryController.midDrag)
                return;

            ClickBoost(id);
        }

        private static void ClickBoost(int id)
        {
            if (Input.GetKey(KeyCode.Q))
            {
                _allowBoosts = 0;
                Plugin.Character.inventoryController.applyAllBoosts(id);
            }

            else if (Input.GetKey(KeyCode.W))
            {
                _allowBoosts = 1;
                Plugin.Character.inventoryController.applyAllBoosts(id);
            }

            else if (Input.GetKey(KeyCode.E))
            {
                _allowBoosts = 2;
                Plugin.Character.inventoryController.applyAllBoosts(id);
            }

            _allowBoosts = -1;
        }

        [HarmonyTranspiler, HarmonyPatch(typeof(InventoryController), "applyAllBoosts")]
        private static IEnumerable<CodeInstruction> InventoryController_applyAllBoosts_transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var removable = typeof(Equipment).GetField("removable");

            var cm = new CodeMatcher(instructions)
                .MatchForward(true,
                    new CodeMatch(OpCodes.Ldfld, removable),
                    new CodeMatch(OpCodes.Brfalse));

            var brTarget = (Label)cm.Operand;

            cm.Advance(1)
                .Insert(new CodeInstruction(OpCodes.Ldloc_2), // id2 (boost id)
                    new CodeInstruction(Transpilers.EmitDelegate(allowBoost)),
                    new CodeInstruction(OpCodes.Brfalse, brTarget));

            return cm.InstructionEnumeration();//.DumpToLog();
        }

        private static bool allowBoost(int id)
        {
            return _allowBoosts == -1 || (id - 1) / 13 == _allowBoosts;
        }
    }
}
