using EntangledShift.Runtime.Item;
using UnityEngine;

namespace EntangledShift.Runtime.Inventory
{
    [System.Serializable]
    public struct InventoryStartItems
    {
        [SerializeField] private ItemData _item;
        [SerializeField] private int _amount;
        [field: SerializeField] public bool IsActive { get; private set; }

        public ItemData Item => _item;
        public int Amount => _amount;
    }
}
