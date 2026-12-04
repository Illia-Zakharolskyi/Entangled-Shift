using EntangledShift.Runtime.Item;
using UnityEngine;

namespace EntangledShift.Runtime.Inventory
{
    public class ItemSlotSwap : MonoBehaviour
    {
        [Header("Scriptable Objects")]
        [SerializeField] private InventoryEvents _events;

        private void OnEnable()
        {
            _events.OnSwapSlots += SwapSlots;
        }
        private void OnDisable()
        {
            _events.OnSwapSlots -= SwapSlots;
        }

        public void SwapSlots(InventorySlotUI slot1, InventorySlotUI slot2)
        {
            IItemContainer container1 = slot1.Container;
            IItemContainer container2 = slot2.Container;

            InventorySlot data1 = container1.GetSlot(slot1.Index);
            InventorySlot data2 = container2.GetSlot(slot2.Index);

            if (data1.IsEmpty) return;

            if (data2.IsEmpty)
            {
                data2.amount = data1.amount;
                data2.item = data1.item;

                container1.RemoveItemIndex(slot1.Index);

                container1.UpdateSlot(slot1.Index);
                container2.UpdateSlot(slot2.Index);
                return;
            }

            bool isAddable = IsSlotsAddable(slot1, slot2);
            if (isAddable)
            {
                if (data1.amount + data2.amount <= slot1.Data.MaxStackSize)
                {
                    data2.amount += data1.amount;
                    container1.RemoveItemIndex(slot1.Index);

                    container1.UpdateSlot(slot1.Index);
                    container2.UpdateSlot(slot2.Index);
                    return;
                }
                else
                {
                    int spaceLeft = slot1.Data.MaxStackSize - data2.amount;
                    data2.amount += spaceLeft;
                    data1.amount -= spaceLeft;

                    container1.UpdateSlot(slot1.Index);
                    container2.UpdateSlot(slot2.Index);
                    return;
                }
            }

            ItemData tempItem = data1.item;
            int tempAmount = data1.amount;

            data1.item = data2.item;
            data1.amount = data2.amount;

            data2.item = tempItem;
            data2.amount = tempAmount;

            container1.UpdateSlot(slot1.Index);
            container2.UpdateSlot(slot2.Index);
        }

        private bool IsSlotsAddable(InventorySlotUI slot1, InventorySlotUI slot2)
        {
            return slot1.Data != null && slot2.Data != null && slot1.Data.IsStackable && slot2.Data.IsStackable && slot1.Data.Id == slot2.Data.Id;
        }
    }
}
