using System.Linq;
using HarmonyLib;

namespace jshepler.ngu.mods
{
    [HarmonyPatch]
    internal class AutoFilterWhenMaxxed
    {
        private static int[] _ignoreItemIds =
        {
            53, 76, 94, 142, 170, 229, 295, 388, 430,   // pendant ids except last one
            67, 128, 169, 230, 296, 389, 431,           // looty ids, except last one
            120, 154                                    // flubber, walderp's cane

            // misc items
            , 92 // giant seed
            , 66, 163 // wandoos
            , 367, 368, 369, 370, 371, 372 // glop ingredients and glop
        };

        [HarmonyPostfix, HarmonyPatch(typeof(Equipment), "mergeItem"), HarmonyPatch(typeof(Equipment), "levelUp")]
        private static void InventoryController_levelUp_postfix(Equipment __instance)
        {
            var character = Plugin.Character;
            var id = __instance.id;

            if (!character.arbitrary.lootFilter
                || __instance.level < 100
                || character.inventory.itemList.itemFiltered[id]
                || (!__instance.isEquipment() && __instance.type != part.Misc)
                || character.beastQuestController.isQuestItem(id)
                || _ignoreItemIds.Contains(id)

                // ignore gerbil in sad for those that want to farm it to red border grey liquid
                || (id == 195 && character.settings.rebirthDifficulty == difficulty.sadistic))
                return;

            character.inventory.itemList.itemFiltered[id] = true;
            Plugin.ShowNotification($"<b>{character.itemInfo.itemName[id]}</b> has been auto-filtered.");
        }


        // wandoos items get auto filtered when the OS level reaches 100
        [HarmonyPostfix, HarmonyPatch(typeof(ItemController), "consumeItem")]
        private static void ItemController_consumeItem_postfix(ItemController __instance)
        {
            var character = __instance.character;
            var slotId = __instance.id;
            var itemId = character.inventory.inventory[slotId].id;

            if (itemId != 66 && itemId != 163)
                return;

            if (itemId == 66 && character.wandoos98.OSlevel < 100)
                return;

            if (itemId == 163 && character.wandoos98.XLLevels < 100)
                return;

            character.inventory.itemList.itemFiltered[itemId] = true;
            Plugin.ShowNotification($"<b>{character.itemInfo.itemName[itemId]}</b> has been auto-filtered.");
        }
    }
}
