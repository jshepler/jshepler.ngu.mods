using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace jshepler.ngu.mods
{
    internal class LoadoutItemDragDrop : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
    {
        // the controller this component is added to
        // set after Awake/OnEnable, but before Start/Update
        public LoadoutDisplayController controller;

        private static Character character;
        private static ItemNameDesc itemInfo;
        private static Image ghostImage;
        private static LoadoutDisplayController sourceController;

        private bool isDragging = false;

        public void Start()
        {
            if (character == null)
            {
                character = controller.character;
                itemInfo = character.itemInfo;

                ghostImage = character.inventoryController.inventory[0].ghost;
            }
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (controller.id < 0)
                return;

            var invSlotId = controller.GetInventorySlotId();
            if (invSlotId == -1000)
                return;

            var itemId = controller.GetItem().id;
            if (itemId < 0)
                return;

            ghostImage.sprite = itemInfo.graphic[itemId];
            sourceController = controller;
            isDragging = true;
            e.eligibleForClick = false; // supress firing click event if dropped on itself
        }

        public void OnEndDrag(PointerEventData e)
        {
            ghostImage.transform.position = new Vector3(-2000f, -2000f);
            sourceController = null;
            isDragging = false;
        }

        public void OnDrag(PointerEventData e)
        {
            if (isDragging)
                ghostImage.transform.position = new Vector3(Input.mousePosition.x - 6f, Input.mousePosition.y + 6f);
        }

        // called on drop target, i.e. controller is the drop target's controller
        // note: e.pointerDrag is the source's gameObject, if needed
        // I chose to stash the source's controller on begin drag instead of doing getComponent()
        public void OnDrop(PointerEventData e)
        {
            if (sourceController == null || sourceController == this || controller.id < 0)
                return;

            var sourceInvSlotId = sourceController.GetInventorySlotId();
            var targetInvSlotId = controller.GetInventorySlotId();

            sourceController.SetInventorySlotId(targetInvSlotId);
            controller.SetInventorySlotId(sourceInvSlotId);

            sourceController.updateItem();
            controller.updateItem();
        }
    }
}
