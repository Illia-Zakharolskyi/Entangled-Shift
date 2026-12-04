using EntangledShift.Runtime.Item;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EntangledShift.Runtime.Inventory
{
    public class Inventory
    {
        public static InventorySlot[] Slots { get; private set; }
        public static InventorySlotUI[] SlotsUI { get; private set; }
        public InventorySlotUI[] MainSlotsUI;
        public InventorySlotUI[] HotbarSlotsUI;
        public static int CurrentSlotIndex { get; private set; } = 0;
        private IItemContainer _reference;
        private InventoryEvents _events;
        private Dictionary<ItemData, int> _itemCounts = new();

        public Inventory(int capacity, InventorySlotUI[] mainSlots, InventorySlotUI[] hotbarSlots, List<InventoryStartItems> _items, IItemContainer reference, InventoryEvents events)
        {
            Slots = new InventorySlot[capacity];
            SlotsUI = new InventorySlotUI[capacity];
            MainSlotsUI = new InventorySlotUI[mainSlots.Length];
            HotbarSlotsUI = new InventorySlotUI[hotbarSlots.Length];
            _reference = reference;
            _events = events;


            int indexGeneral = 0;

            for (int localIndex = 0; localIndex < HotbarSlotsUI.Length; localIndex++)
            {
                InitializeSlot(hotbarSlots[localIndex], indexGeneral, HotbarSlotsUI, localIndex);
                indexGeneral++;
            }

            for (int localIndex = 0; localIndex < MainSlotsUI.Length; localIndex++)
            {
                InitializeSlot(mainSlots[localIndex], indexGeneral, MainSlotsUI, localIndex);
                indexGeneral++;
            }

            foreach (var item in _items)
            {
                if (item.Item != null && item.Amount > 0 && item.IsActive)
                {
                    AddItem(item.Item, item.Amount);
                }
            }
        }

        private void InitializeSlot(InventorySlotUI slotReal, int indexGeneral, InventorySlotUI[] slotsForInit, int indexLocal)
        {

            slotsForInit[indexLocal] = slotReal;
            slotsForInit[indexLocal].Clear();
            slotsForInit[indexLocal].Initialize(indexGeneral, _reference);

            SlotsUI[indexGeneral] = slotReal;
            Slots[indexGeneral] = new InventorySlot(null, 0, indexGeneral);
        }

        public void AddItem(ItemData itemToAdd, int amount = 1)
        {
            if (itemToAdd == null || amount <= 0) return;
            _itemCounts.Add(itemToAdd, amount);

            if (itemToAdd.IsStackable)
            {
                foreach (InventorySlot slot in Slots)
                {
                    if (slot.item == itemToAdd && slot.amount < itemToAdd.MaxStackSize)
                    {
                        int spaceLeft = itemToAdd.MaxStackSize - slot.amount;
                        int toAdd = Mathf.Min(spaceLeft, amount);

                        slot.amount += toAdd;
                        amount -= toAdd;

                        SlotsUI[slot.index].ChangeData(itemToAdd);
                        UpdateSlot(slot.index);

                        if (amount <= 0)
                        {
                            return;
                        }
                    }
                }
            }

            while (amount > 0)
            {
                InventorySlot emptySlot = Slots.FirstOrDefault(s => s.IsEmpty);
                if (emptySlot == null)
                {
                    Debug.LogWarning("[Inventory] Inventory is full!");
                    return;
                }

                int toAdd = itemToAdd.IsStackable ? Mathf.Min(itemToAdd.MaxStackSize, amount) : 1;
                emptySlot.item = itemToAdd;
                emptySlot.amount = toAdd;
                amount -= toAdd;

                SlotsUI[emptySlot.index].ChangeData(itemToAdd);
                UpdateSlot(emptySlot.index);
            }
        }

        public void RemoveItem(ItemData itemToRemove, int amount = 1)
        {
            _itemCounts[itemToRemove] -= amount;
            if (_itemCounts[itemToRemove] <= 0)
            {
                _itemCounts.Remove(itemToRemove);
            }

            foreach (InventorySlot slot in Slots)
            {
                if (slot.item == itemToRemove)
                {
                    if (slot.amount > amount)
                    {
                        slot.amount -= amount;
                        amount = 0;
                    }
                    else
                    {
                        amount -= slot.amount;
                        slot.item = null;
                        SlotsUI[slot.index].ChangeData(null);
                        slot.amount = 0;
                    }
                    UpdateSlot(slot.index);
                    if (amount <= 0)
                    {
                        break;
                    }
                }
            }
        }

        public void RemoveActiveSlot(int amount)
        {
            if (Slots[CurrentSlotIndex].IsEmpty) return;

            InventorySlot slot = Slots[CurrentSlotIndex];
            InventorySlotUI slotUI = SlotsUI[CurrentSlotIndex];

            _itemCounts[slot.item] -= amount;
            if (_itemCounts[slot.item] <= 0)
            {
                _itemCounts.Remove(slot.item);
            }
            slot.amount -= amount;
            Debug.Log(slot.amount);

            if (slot.amount <= 0)
            {
                slot.Clear();
            }

            slotUI.UpdateUI(slot);
            _events.InvokeActiveSlotChange(slotUI);
        }

        public void RemoveItemIndex(int index)
        {
            if (!Slots[index].IsEmpty)
            {
                _itemCounts.Remove(Slots[index].item);
                Slots[index].Clear();
                UpdateSlot(index);
            }
        }

        public void SetActiveSlot(int newSlot)
        {
            CurrentSlotIndex = newSlot;
        }

        public InventorySlot GetSlot(int index)
        {
            return Slots[index];
        }

        public void OnOpen()
        {
            foreach (InventorySlotUI slot in MainSlotsUI)
            {
                slot.Show();
            }
            UpdateAllSlots();
        }

        public void OnClose()
        {
            foreach (InventorySlotUI slot in MainSlotsUI)
            {
                slot.Hide();
            }
        }

        public void UpdateSlot(int index)
        {
            if (index < 0 || index >= Slots.Length) return;

            SlotsUI[index].ChangeData(Slots[index].item);
            SlotsUI[index].UpdateUI(Slots[index]);

            if (index == CurrentSlotIndex)
            {
                _events.InvokeActiveSlotChange(HotbarSlotsUI[CurrentSlotIndex]);
            }
        }

        public void UpdateAllSlots()
        {
            for (int i = 0; i < Slots.Length; i++)
            {
                UpdateSlot(i);
            }
        }

        public static void ChangeActiveSlot(int newIndex)
        {
            CurrentSlotIndex = newIndex;
        }

        public bool IsEnoughResources(RecipeItemData recipe)
        {
            foreach (var resource in recipe.Ingredients)
            {
                if (!_itemCounts.ContainsKey(resource.Item) || _itemCounts[resource.Item] < resource.Amount)
                {
                    return false;
                }
            }
            return true;
        }
    }
}