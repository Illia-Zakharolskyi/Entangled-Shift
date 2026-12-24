using EntangledShift.Runtime.Item;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EntangledShift.Runtime.Inventory
{
    public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerClickHandler
    {
        [SerializeField] private Image icon;
        [SerializeField] private Sprite defaultSprite;
        [SerializeField] private Color defaultColor;
        [SerializeField] private TextMeshProUGUI amountText;
        [SerializeField] private InventoryEvents _events;
        [SerializeField] private GameObject _activeFrame;

        private int _index;
        private ItemData _data;
        public Image Icon => icon;
        public int Index => _index;
        public ItemData Data => _data;
        public GameObject ActiveFrame => _activeFrame;
        private IItemContainer _container;
        public IItemContainer Container => _container;
        public void Initialize(int index, IItemContainer container)
        {
            _index = index;
            _index = index;
            _container = container;
        }

        public void ChangeData(ItemData data)
        {
            _data = data;
        }

        public void UpdateUI(InventorySlot slot)
        {
            if (slot == null || slot.IsEmpty)
            {
                Clear();
            }

            if (slot.IsEmpty)
            {
                icon.sprite = defaultSprite;
                amountText.enabled = false;
                icon.color = defaultColor;
            }
            else
            {
                icon.sprite = slot.item.Icon;
                icon.color = new Color(255, 255, 255, 255);
                _data = slot.item;

                if (slot.item.IsStackable && slot.amount > 1)
                {
                    amountText.text = slot.amount.ToString();
                    amountText.enabled = true;
                }
                else
                {
                    amountText.enabled = false;
                }
            }
        }

        public void Clear()
        {
            _data = null;
            icon.sprite = defaultSprite;
            amountText.enabled = false;
            icon.color = defaultColor;
        }

        public void Show()
        {
            icon.color = _data != null ? new Color(255, 255, 255, 255) : new Color(255, 255, 255, 0);
        }

        public void Hide()
        {
            icon.color = new Color(255, 255, 255, 0);
        }

        #region Drag & Drop, Click
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.clickCount == 2 && eventData.button == PointerEventData.InputButton.Left && Container is InventorySystem)
            {
                _events.InvokeSlotDoubleClick(this);
            }
            else if (eventData.clickCount == 1 && eventData.button == PointerEventData.InputButton.Left)
            {
                _events.InvokeSlotTooltip(this);
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (icon.sprite == defaultSprite)
            {
                return;
            }
            _events.InvokeSlotStartDrag(this);
        }

        public void OnDrag(PointerEventData eventData)
        {
            _events.InvokeSlotDragging();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _events.InvokeSlotEndDrag(this);
        }

        public void OnDrop(PointerEventData eventData)
        {
            InventorySlotUI draggedSlot = eventData.pointerDrag?.GetComponent<InventorySlotUI>();

            if (draggedSlot == null)
            {
                return;
            }

            if (draggedSlot == this)
            {
                return;
            }

            _events.InvokeSwapSlots(draggedSlot, this);
        }
        #endregion
    }
}