using EntangledShift.Runtime.Item;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace EntangledShift.Runtime.Inventory
{
	public class InventorySystem : MonoBehaviour, IItemContainer
	{
		[Header("Scriptable Objects")]
		[SerializeField] private InventoryEvents _events;
		[SerializeField] private UIEvents _eventsUI;
		[SerializeField] private GameUIData _data;

		[Header("Slots Parents")]
		[SerializeField] private Transform _mainSlotsParent;
		[SerializeField] private Transform _hotbarSlotsParent;

		[Header("Settings")]
		[SerializeField] private int _capacity = 36;
		[SerializeField] private bool _startupItemsEnabled = true;
		[SerializeField] private List<InventoryStartItems> _items;
		public Inventory Model { get; private set; }
		private ActiveSlotSelector _activeSlotSelector;

		private Actions _actions;
		private bool _isOpen = false;

		public int GetEmptySlots() => Model.EmptySlots;

		private void Awake()
		{
			InventorySlotUI[] mainSlotsUI = _mainSlotsParent.GetComponentsInChildren<InventorySlotUI>(true);
			InventorySlotUI[] hotbarSlotsUI = _hotbarSlotsParent.GetComponentsInChildren<InventorySlotUI>(true);

			_actions = new Actions();
			Model = new Inventory(_capacity, mainSlotsUI, hotbarSlotsUI, _items, this, _events, _startupItemsEnabled);
			_activeSlotSelector = new ActiveSlotSelector(Model, _events);
			_data.isChestOpen = false;
		}

		public InventorySlot GetSlot(int index)
		{
			return Model.GetSlot(index);
		}


		private void OnEnable()
		{
			_actions.Enable();
			_actions.UI.ScrollWheel.performed += OnScroll;
			_actions.Player.ActiveSlot.performed += OnActiveSlot;
			_actions.Player.OpenInventory.performed += OnOpen;
			_events.OnItemAdd += AddItem;
			_events.OnItemRemove += RemoveItem;
			_events.OnItemRemoveIndex += RemoveItemIndex;
			_events.OnOpen += OnOpen;
			_events.OnClose += OnClose;
			_events.OnActiveSlotRemove += RemoveActiveSlot;
			_events.OnLogicalItemAdd += AddLogicalItem;
			_events.OnSlotDoubleClick += TryAddToHotbar;
		}

		private void OnDisable()
		{
			_actions.Disable();
			_actions.UI.ScrollWheel.performed -= OnScroll;
			_actions.Player.ActiveSlot.performed -= OnActiveSlot;
			_actions.Player.OpenInventory.performed -= OnOpen;
			_events.OnItemAdd -= AddItem;
			_events.OnItemRemove -= RemoveItem;
			_events.OnItemRemoveIndex -= RemoveItemIndex;
			_events.OnOpen -= OnOpen;
			_events.OnClose -= OnClose;
			_events.OnActiveSlotRemove -= RemoveActiveSlot;
			_events.OnLogicalItemAdd -= AddLogicalItem;
			_events.OnSlotDoubleClick -= TryAddToHotbar;
		}

		public void OnSlotSwitchingAllow()
		{
			_actions.UI.ScrollWheel.performed += OnScroll;
			_actions.Player.ActiveSlot.performed += OnActiveSlot;
		}

		public void OnSlotSwitchingDeny()
		{
			_actions.UI.ScrollWheel.performed -= OnScroll;
			_actions.Player.ActiveSlot.performed -= OnActiveSlot;
		}

		private void OnOpen()
		{
			Model.OnOpen();
		}

		private void OnOpen(InputAction.CallbackContext context)
		{
			if (_data.isChestOpen) return;
			if (!_isOpen)
			{
				_eventsUI.InvokeInventoryOpen();
				_isOpen = true;
			}
			else
			{
				_eventsUI.InvokeInventoryClose();
				_isOpen = false;
			}
		}

		private void OnClose()
		{
			if (_data.isChestOpen) return;
			Model.OnClose();
		}

		public void AddItem(ItemData itemToAdd, int amount = 1)
		{
			Model.AddItem(itemToAdd, amount);
		}

		public void RemoveItem(ItemData itemToRemove, int amount = 1)
		{
			Model.RemoveItem(itemToRemove, amount);
		}

		private void RemoveActiveSlot(int amount)
		{
			Model.RemoveActiveSlot(amount);
		}

		public void RemoveItemIndex(int index)
		{
			Model.RemoveItemIndex(index);
		}

		private void OnScroll(InputAction.CallbackContext context)
		{
			if (EventSystem.current.IsPointerOverGameObject()) return;
			_activeSlotSelector.OnScroll(context);
		}

		private void OnActiveSlot(InputAction.CallbackContext context)
		{
			_activeSlotSelector.OnActiveSlot(context);
		}

		public void UpdateSlot(int index)
		{
			Model.UpdateSlot(index);
		}

		public bool IsEnoughtItem(RecipeItemData recipe)
		{
			return Model.IsEnoughResources(recipe);
		}

		public int GetItemAmount(ItemData item)
		{
			return Model.GetItemAmount(item);
		}

		// <summary>
		/// Logical addition of an item for fixing a bug because of ItemSlotSwap where slots are swapped physically and method RemoveItem is called but not AddItem, so the item count is not updated correctly. This method is used to fix that issue.
		/// </summary>The item to add.The quantity of the item to add.
		public void AddLogicalItem(ItemData itemToAdd, int amount = 1)
		{
			Model.AddLogicalItem(itemToAdd, amount);
		}

		public void TryAddToHotbar(InventorySlotUI slot)
		{
			Model.TryAddToHotbar(slot);
		}
	}
}