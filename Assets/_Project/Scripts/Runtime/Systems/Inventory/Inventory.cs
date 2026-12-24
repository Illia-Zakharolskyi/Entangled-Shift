using EntangledShift.Runtime.Extensions;
using EntangledShift.Runtime.Item;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EntangledShift.Runtime.Inventory
{
	public class Inventory
	{
		public enum EndOperation
		{
			InvalidParameters,
			Success,
			NotEnoughStorage
		}

		public static InventorySlot[] Slots { get; private set; }
		public static InventorySlotUI[] SlotsUI { get; private set; }
		public InventorySlotUI[] MainSlotsUI;
		public InventorySlotUI[] HotbarSlotsUI;
		public static int CurrentSlotIndex { get; private set; } = 0;
		private IItemContainer _reference;
		private InventoryEvents _events;
		private Dictionary<ItemData, int> _itemCounts = new();
		public int EmptySlots { get; private set; }

		public Inventory(int capacity, InventorySlotUI[] mainSlots, InventorySlotUI[] hotbarSlots, List<InventoryStartItems> _items, IItemContainer reference, InventoryEvents events, bool startupItemsEnabled)
		{
			Slots = new InventorySlot[capacity];
			SlotsUI = new InventorySlotUI[capacity];
			MainSlotsUI = new InventorySlotUI[mainSlots.Length];
			HotbarSlotsUI = new InventorySlotUI[hotbarSlots.Length];
			_reference = reference;
			_events = events;

			EmptySlots = capacity;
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

			if (!startupItemsEnabled) return;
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

		public EndOperation AddItem(ItemData itemToAdd, int amount = 1)
		{
			if (itemToAdd == null || amount <= 0) return EndOperation.InvalidParameters;
			DictionaryExtensions.AddOrUpdate(_itemCounts, itemToAdd, amount);

			// if item is stackable, before adding to empty slots, we search for the same item in the inventory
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
							return EndOperation.Success;
						}
					}
				}
			}

			// while amount to add is more than 0, we search for empty slots and use them
			while (amount > 0)
			{
				InventorySlot emptySlot = Slots.FirstOrDefault(s => s.IsEmpty);
				if (emptySlot == null)
				{
					Debug.LogWarning("[Inventory] Inventory is full!");
					return EndOperation.NotEnoughStorage;
				}

				EmptySlots--;
				int toAdd = itemToAdd.IsStackable ? Mathf.Min(itemToAdd.MaxStackSize, amount) : 1;
				emptySlot.item = itemToAdd;
				emptySlot.amount = toAdd;
				amount -= toAdd;

				SlotsUI[emptySlot.index].ChangeData(itemToAdd);
				UpdateSlot(emptySlot.index);
			}
			return EndOperation.Success;
		}

		public void AddItemIndex(ItemData itemToAdd, int amount, int index)
		{
			if (itemToAdd == null) return;
			InventorySlot slot = Slots[index];
			var operation = DictionaryExtensions.AddOrUpdate(_itemCounts, itemToAdd, amount);
			if (operation == DictionaryExtensions.EndOperation.Add) EmptySlots--;

			slot.item = itemToAdd;
			slot.amount = amount;
			SlotsUI[slot.index].ChangeData(itemToAdd);
			UpdateSlot(slot.index);
		}

		public void RemoveItem(ItemData itemToRemove, int amount = 1)
		{
			var operation = DictionaryExtensions.SubractOrRemove(_itemCounts, itemToRemove, amount);
			if (operation == DictionaryExtensions.EndOperation.Remove) EmptySlots++;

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

			var operation = DictionaryExtensions.SubractOrRemove(_itemCounts, slot.item, amount);
			if (operation == DictionaryExtensions.EndOperation.Remove) EmptySlots++;

			slot.amount -= amount;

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
				DictionaryExtensions.SubractOrRemove(_itemCounts, Slots[index].item, Slots[index].amount); // no subtract here bc -[allAmount]
				EmptySlots++;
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

		public int GetItemAmount(ItemData item)
		{
			if (_itemCounts.ContainsKey(item))
			{
				return _itemCounts[item];
			}
			else
			{
				return 0;
			}
		}

		/// <summary>
		/// Logical addition of an item for fixing a bug because of ItemSlotSwap where slots are swapped physically and method RemoveItem is called but not AddItem, so the item count is not updated correctly. This method is used to fix that issue.
		/// </summary>The item to add.The quantity of the item to add.
		public void AddLogicalItem(ItemData itemToAdd, int amount = 1)
		{
			DictionaryExtensions.AddOrUpdate(_itemCounts, itemToAdd, amount);
		}

		/// <summary>
		/// if double clicked then player wants to add this item to hotbar
		/// </summary>
		public void TryAddToHotbar(InventorySlotUI slotUI)
		{
			InventorySlotUI emptySlot = null;
			foreach (var hotbarSlot in HotbarSlotsUI)
			{
				if (Slots[hotbarSlot.Index].IsEmpty)
				{
					emptySlot = hotbarSlot;
					break;
				}
			}
			if (emptySlot == null) return;
			AddItemIndex(slotUI.Data, slotUI.Container.GetSlot(slotUI.Index).amount, emptySlot.Index);
			RemoveItemIndex(slotUI.Index);
		}

		/// <summary>
		/// Idk why, but we need this to remove bugs
		/// in case we, e.g. are swapping slots with chest
		/// </summary>
		public void AdjustItemCount(ItemData item, int delta)
		{
			if (item == null || delta == 0) return;

			if (delta > 0)
				DictionaryExtensions.AddOrUpdate(_itemCounts, item, delta);
			else
				DictionaryExtensions.SubractOrRemove(_itemCounts, item, -delta);
		}
	}
}
