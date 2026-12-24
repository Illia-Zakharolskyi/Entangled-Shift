using EntangledShift.Runtime.Bootstrap;
using EntangledShift.Runtime.Item;
using System;
using UnityEngine;

namespace EntangledShift.Runtime.Inventory
{
    public class ItemSlotSwap : MonoBehaviour
    {
        [Header("Scriptable Objects")]
        [SerializeField] private InventoryEvents _events;
        [SerializeField] private AudioClip _clip;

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

            Action<IItemContainer, ItemData, int> syncCount = container1 == container2
                ? (_, _, _) => { }
            : (container, item, delta) =>
            {
                if (container != null && item != null && delta != 0 && container is InventorySystem inv)
                    inv.AddLogicalItem(item, delta);
            };

            if (data2.IsEmpty)
            {
                ItemData movedItem = data1.item;
                int movedAmount = data1.amount;

                data2.item = movedItem;
                data2.amount = movedAmount;
                data1.Clear();

                syncCount(container1, movedItem, -movedAmount);
                syncCount(container2, movedItem, movedAmount);
            }
            else if (IsSlotsAddable(slot1, slot2))
            {
                int spaceLeft = slot1.Data.MaxStackSize - data2.amount;
                if (spaceLeft > 0)
                {
                    ItemData movedItem = data1.item;
                    int movedAmount = Mathf.Min(spaceLeft, data1.amount);

                    data2.amount += movedAmount;
                    data1.amount -= movedAmount;
                    if (data1.amount <= 0) data1.Clear();

                    syncCount(container1, movedItem, -movedAmount);
                    syncCount(container2, movedItem, movedAmount);
                }
            }
            else
            {
                (data1.item, data2.item) = (data2.item, data1.item);
                (data1.amount, data2.amount) = (data2.amount, data1.amount);

                syncCount(container1, data2.item, -data2.amount);
                syncCount(container1, data1.item, data1.amount);

                syncCount(container2, data1.item, -data1.amount);
                syncCount(container2, data2.item, data2.amount);
            }

            container1.UpdateSlot(slot1.Index);
            container2.UpdateSlot(slot2.Index);

            if (AudioController.Instance) AudioController.Instance.PlayOneShotUISound(_clip);
        }




        private bool IsSlotsAddable(InventorySlotUI slot1, InventorySlotUI slot2)
        {
            return slot1.Data != null && slot2.Data != null && slot1.Data.IsStackable && slot2.Data.IsStackable && slot1.Data.Id == slot2.Data.Id;
        }
    }
}
