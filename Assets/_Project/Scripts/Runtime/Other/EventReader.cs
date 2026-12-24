using EntangledShift.Runtime.Building;
using EntangledShift.Runtime.Inventory;
using EntangledShift.Runtime.Player;
using UnityEngine;

public class EventReader : MonoBehaviour
{
    [SerializeField] private InventoryEvents _inventoryEvents;
    [SerializeField] private UIEvents _events;
    [SerializeField] private PlayerMouseLook _look;
    [SerializeField] private EntangledShift.Runtime.Player.PlayerController _controller;
    [SerializeField] private EquipmentManager _manager;
    [SerializeField] private InventorySystem _inventory;
    [SerializeField] private GameUIData _data;
    [SerializeField] private BuildSystem _system;

    private void OnEnable()
    {
        _inventoryEvents.OnOpen += OnInventoryOpen;
        _inventoryEvents.OnClose += OnInventoryClose;
        _events.OnPause += OnPauseOpen;
        _events.OnUnPause += OnPauseClose;
        _events.OnChestOpen += OnChestOpen;
        _events.OnChestClose += OnChestClose;
        _events.OnQuestPanelOpen += OnQuestPanelOpen;
        _events.OnQuestPanelClose += OnQuestPanelClose;
    }

    private void OnDisable()
    {
        _inventoryEvents.OnOpen -= OnInventoryOpen;
        _inventoryEvents.OnClose -= OnInventoryClose;
        _events.OnPause -= OnPauseOpen;
        _events.OnUnPause -= OnPauseClose;
        _events.OnChestOpen -= OnChestOpen;
        _events.OnChestClose -= OnChestClose;
    }

    private void OnInventoryOpen()
    {
        _look.OnCursorUnlock();
    }

    private void OnInventoryClose()
    {
        if (!_data.isChestOpen)
        {
            _look.OnCursorLock();
        }
    }

    private void OnChestOpen()
    {
        _data.isChestOpen = true;
        _events.InvokeInventoryOpen();
        _look.OnCursorUnlock();
        _look.enabled = false;
        _controller.enabled = false;
        _system.BuildingEnabled = false;
    }

    private void OnChestClose()
    {
        _data.isChestOpen = false;
        _events.InvokeInventoryClose();
        _look.OnCursorLock();
        _look.enabled = true;
        _controller.enabled = true;
        _system.BuildingEnabled = true;
    }

    private void OnPauseOpen()
    {
        _system.BuildingEnabled = false;
        _look.OnCursorUnlock();
        _look.enabled = false;
        _controller.enabled = false;
        _manager.enabled = false;

    }

    private void OnPauseClose()
    {
        _look.enabled = true;
        _controller.enabled = true;
        _manager.enabled = true;
        _inventory.enabled = true;
        _system.BuildingEnabled = true;
        _look.OnCursorLock();
    }

    private void OnQuestPanelOpen()
    {
        _look.OnCursorUnlock();
        _data.isQuestPanelOpen = true;
    }

    private void OnQuestPanelClose()
    {
        _look.OnCursorLock();
        _data.isQuestPanelOpen = false;
    }
}
