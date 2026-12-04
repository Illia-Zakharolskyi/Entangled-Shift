using EntangledShift.Runtime.Item;
using System.Collections.Generic;
using UnityEngine;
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
        [SerializeField] private List<InventoryStartItems> _items;
        private Inventory _inventory;
        private ActiveSlotSelector _activeSlotSelector;

        private Actions _actions;
        private bool _isOpen = false;


        private void Awake()
        {
            InventorySlotUI[] mainSlotsUI = _mainSlotsParent.GetComponentsInChildren<InventorySlotUI>(true);
            InventorySlotUI[] hotbarSlotsUI = _hotbarSlotsParent.GetComponentsInChildren<InventorySlotUI>(true);

            _actions = new Actions();
            _inventory = new Inventory(_capacity, mainSlotsUI, hotbarSlotsUI, _items, this, _events);
            _activeSlotSelector = new ActiveSlotSelector(_inventory, _events);
        }

        public InventorySlot GetSlot(int index)
        {
            return _inventory.GetSlot(index);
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
            _inventory.OnOpen();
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
            _inventory.OnClose();
        }

        public void AddItem(ItemData itemToAdd, int amount = 1)
        {
            _inventory.AddItem(itemToAdd, amount);
        }

        public void RemoveItem(ItemData itemToRemove, int amount = 1)
        {
            _inventory.RemoveItem(itemToRemove, amount);
        }

        private void RemoveActiveSlot(int amount)
        {
            _inventory.RemoveActiveSlot(amount);
        }

        public void RemoveItemIndex(int index)
        {
            _inventory.RemoveItemIndex(index);
        }

        private void OnScroll(InputAction.CallbackContext context)
        {
            _activeSlotSelector.OnScroll(context);
        }

        private void OnActiveSlot(InputAction.CallbackContext context)
        {
            _activeSlotSelector.OnActiveSlot(context);
        }

        public void UpdateSlot(int index)
        {
            _inventory.UpdateSlot(index);
        }

        public bool IsEnoughResources(RecipeItemData recipe)
        {
            return _inventory.IsEnoughResources(recipe);
        }
    }
}