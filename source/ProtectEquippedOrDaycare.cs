using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.EventSystems;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class ProtectEquippedOrDaycare
    {
        private static List<int> _boostBlockSlotIDs => ModSave.Data.AutoBoostBlockSlotIDs;
        private static bool _autoBoosting = false;

        private static List<int> _mergeBlockSlotIDs => ModSave.Data.AutoMergeBlockSlotIDs;
        private static bool _autoMerging = false;

        [HarmonyPrefix, HarmonyPatch(typeof(LoadoutController), "OnPointerClick")]
        private static bool LoadoutController_OnPointerClick_prefix(PointerEventData eventData, LoadoutController __instance)
        {
            var slotId = __instance.id;

            if (slotId == -100
                || eventData.button == PointerEventData.InputButton.Right
                || (!Plugin.ShiftIsDown && !Plugin.AltIsDown))
                return true;

            if (Plugin.ShiftIsDown)
            {
                var item = __instance.character.inventory.GetItem(slotId);
                item.removable = !item.removable;
                __instance.updateItem();
            }

            else if (Plugin.AltIsDown)
            {
                if (Plugin.ControlIsDown)
                {
                    if (!_mergeBlockSlotIDs.Remove(slotId))
                        _mergeBlockSlotIDs.Add(slotId);
                }

                else
                {
                    if (!_boostBlockSlotIDs.Remove(slotId))
                        _boostBlockSlotIDs.Add(slotId);
                }

                __instance.updateItem();
            }

                return false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(ItemController), "OnPointerClick")]
        private static bool ItemController_OnPointerClick_prefix(PointerEventData eventData, ItemController __instance)
        {
            var slotId = __instance.id;
            var item = __instance.character.inventory.inventory[slotId];

            if (slotId >= __instance.character.inventoryController.totalInvMergeSlots()
                || item.id == 0
                || !item.isEquipment()
                || eventData.button == PointerEventData.InputButton.Right
                || !Plugin.AltIsDown)
                return true;

            if (Plugin.ControlIsDown)
            {
                if (!_mergeBlockSlotIDs.Remove(slotId))
                    _mergeBlockSlotIDs.Add(slotId);
            }

            else
            {
                if (!_boostBlockSlotIDs.Remove(slotId))
                    _boostBlockSlotIDs.Add(slotId);
            }

            __instance.updateItem();
            return false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(DaycareItemController), "OnPointerClick")]
        private static bool DaycareItemController_OnPointerClick_prefix(PointerEventData eventData, DaycareItemController __instance)
        {
            if (eventData.button == PointerEventData.InputButton.Right
                || (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift)))
                return true;

            var item = __instance.character.inventory.daycare[__instance.id];
            item.removable = !item.removable;
            __instance.updateItem();

            return false;
        }

        [HarmonyPostfix, HarmonyPatch(typeof(LoadoutController), "updateItem"), HarmonyPriority(Priority.First)]
        private static void LoadoutController_updateItem_postfix(LoadoutController __instance)
        {
            var slotId = __instance.id;
            if (slotId == -100 || slotId >= 1000000)
                return;

            if (slotId >= 10000 && slotId < 100000 && __instance.toAccessoryIndex() >= __instance.character.inventory.accs.Count)
                return;

            if (slotId == -6 && !__instance.character.inventoryController.weapon2Unlocked())
                return;

            if (__instance.equip().id == 0)
                return;

            var blocked = _boostBlockSlotIDs.Contains(slotId) || _mergeBlockSlotIDs.Contains(slotId);
            __instance.image.color = blocked ? Plugin.ButtonColor_Red : Color.white;
        }

        [HarmonyPostfix, HarmonyPatch(typeof(ItemController), "updateItem")]
        private static void ItemController_updateItem_postfix(ItemController __instance)
        {
            var slotId = __instance.id;
            if (slotId < 0
                || slotId >= __instance.character.inventory.inventory.Count
                || __instance.character.inventory.inventory[slotId].id == 0)
                return;

            var blocked = _boostBlockSlotIDs.Contains(slotId) || _mergeBlockSlotIDs.Contains(slotId);
            __instance.image.color = blocked ? Plugin.ButtonColor_Red : Color.white;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(InventoryController), "autoBoost")]
        private static void InventoryController_autoBoost_prefix()
        {
            _autoBoosting = true;
        }

        [HarmonyPostfix, HarmonyPatch(typeof(InventoryController), "autoBoost")]
        private static void InventoryController_autoBoost_postfix()
        {
            _autoBoosting = false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(InventoryController), "applyAllBoosts")]
        private static bool InventoryController_applyAllBoosts_prefix(int id)
        {
            return !_autoBoosting || !_boostBlockSlotIDs.Contains(id);
        }

        [HarmonyPrefix, HarmonyPatch(typeof(InventoryController), "autoMerge")]
        private static void InventoryController_autoMerge_prefix()
        {
            _autoMerging = true;
        }

        [HarmonyPostfix, HarmonyPatch(typeof(InventoryController), "autoMerge")]
        private static void InventoryController_autoMerge_postfix()
        {
            _autoMerging = false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(InventoryController), "mergeAll")]
        private static bool InventoryController_mergeAll_prefix(int id)
        {
            return !_autoMerging || !_mergeBlockSlotIDs.Contains(id);
        }
    }
}
