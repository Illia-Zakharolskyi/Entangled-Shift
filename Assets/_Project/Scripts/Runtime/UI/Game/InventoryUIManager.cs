using UnityEngine;

namespace EntangledShift
{
    public class InventoryUIManager : MonoBehaviour
    {
        [SerializeField] private GameObject _inventoryPanel;
        [SerializeField] private GameObject _craftPanel;

        public void OpenInventory()
        {
            _inventoryPanel.SetActive(true);
            _craftPanel.SetActive(false);
        }

        public void OpenCrafting()
        {
            _inventoryPanel.SetActive(false);
            _craftPanel.SetActive(true);
        }
    }
}
