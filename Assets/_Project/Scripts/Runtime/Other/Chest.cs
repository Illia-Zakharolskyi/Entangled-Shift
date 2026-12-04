using EntangledShift.Runtime.Bootstrap;
using EntangledShift.Runtime.Building;
using EntangledShift.Runtime.Inventory;
using UnityEngine;

namespace EntangledShift.Runtime.Item
{
    public class Chest : BuildStructure, IMainInteractable, IItemContainer
    {
        [Header("References")]
        [SerializeField] private UIEvents _uiEvents;
        [SerializeField] private AudioClip _audio;
        [field: SerializeField] public Transform Top { get; private set; }
        [SerializeField] private ChestEvents _chestEvents;

        [Header("Item Drop References")]
        [SerializeField] private ItemData _chestItemData;
        [SerializeField] private ItemEvents _itemEvents;

        [Header("Settings")]
        [SerializeField] private int _capacity = 15;
        [SerializeField] private float _animationDestroyDuration;
        [SerializeField] private float _animationDestroyDropHeight;

        private InventorySlot[] _slots;
        private InventorySlotUI[] _slotsUI;
        private ChestData _chestData;
        private bool _isOpen = false;

        protected override void Awake()
        {
            base.Awake();
            _chestData = FindAnyObjectByType<ChestData>();
            _slotsUI = _chestData.slotsParent.GetComponentsInChildren<InventorySlotUI>(true);

            _slots = new InventorySlot[_capacity];
            for (int i = 0; i < _capacity; i++)
            {
                _slots[i] = new InventorySlot(null, 0, i);
            }
        }

        #region IInteractable Implementation
        public string GetPrompt()
        {
            if (!_chestData.HammerTMP.enabled)
            {
                return _isOpen ? "'E' Close" : "'E' Open";
            }
            return "";
        }

        public void MainInteract()
        {
            _isOpen = !_isOpen;
            if (_chestData.ChestPanel != null)
            {
                _chestData.ChestPanel.SetActive(_isOpen);
            }

            if (_isOpen)
            {
                if (_uiEvents != null) _uiEvents.InvokeChestOpen();
                BindAndRefreshUI();
            }
            else
            {
                if (_uiEvents != null) _uiEvents.InvokeChestClose();
            }

            if (AudioController.Instance) AudioController.Instance.PlayOneShotSFXSound(_audio);
            _chestEvents.InvokeChestInteract(this);
        }
        #endregion

        public override void Destroy()
        {
            foreach (InventorySlot slot in _slots)
            {
                if (slot.item == null) continue;
                GameObject obj = Instantiate(slot.item.PrefabToDrop, transform.position, Quaternion.identity, transform.parent);
                obj.AddComponent<WorldItem>();
                WorldItem i = obj.GetComponent<WorldItem>();
                i.Init(slot.item, slot.amount, _events);
                RemoveItemIndex(slot.index);
            }
            AnimateDestroy(_animationDestroyDuration, _animationDestroyDropHeight);
        }

        private void BindAndRefreshUI()
        {
            if (_slotsUI == null) return;

            for (int i = 0; i < _slotsUI.Length && i < _capacity; i++)
            {
                _slotsUI[i].Initialize(i, this);
                _slotsUI[i].UpdateUI(_slots[i]);
            }
        }

        #region IItemContainer Implementation
        public InventorySlot GetSlot(int index)
        {
            return _slots[index];
        }

        public void UpdateSlot(int index)
        {
            if (_slotsUI != null && index >= 0 && index < _slotsUI.Length)
            {
                _slotsUI[index].UpdateUI(_slots[index]);
            }
        }

        public void RemoveItemIndex(int index)
        {
            if (!_slots[index].IsEmpty)
            {
                _slots[index].Clear();
                UpdateSlot(index);
            }
        }
        #endregion
    }
}