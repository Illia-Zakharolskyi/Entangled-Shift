using EntangledShift.Runtime.Inventory;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EntangledShift
{
    public class ActiveSlotSelector
    {
        private Inventory _inventory;
        private InventoryEvents _events;

        public ActiveSlotSelector(Inventory inventory, InventoryEvents events)
        {
            _inventory = inventory;
            _events = events;
        }

        public void OnScroll(InputAction.CallbackContext context)
        {
            Vector2 scrollValue = context.ReadValue<Vector2>();

            if (scrollValue.y != 0)
            {
                int direction = scrollValue.y > 0 ? -1 : 1;

                Inventory.ChangeActiveSlot(Inventory.CurrentSlotIndex + direction);

                if (Inventory.CurrentSlotIndex >= _inventory.HotbarSlotsUI.Length)
                {
                    Inventory.ChangeActiveSlot(0);
                }

                else if (Inventory.CurrentSlotIndex < 0)
                {
                    Inventory.ChangeActiveSlot(_inventory.HotbarSlotsUI.Length - 1);
                }

                _events.InvokeActiveSlotChange(_inventory.HotbarSlotsUI[Inventory.CurrentSlotIndex]);
            }
        }

        public void OnActiveSlot(InputAction.CallbackContext context)
        {
            string keyName = context.control.name;

            if (int.TryParse(keyName, out int digit))
            {
                int index = digit - 1;

                Inventory.ChangeActiveSlot(index);
                _events.InvokeActiveSlotChange(_inventory.HotbarSlotsUI[index]);
            }
        }
    }
}
