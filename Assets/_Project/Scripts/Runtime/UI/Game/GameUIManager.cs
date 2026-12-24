using EntangledShift.Runtime.Bootstrap;
using EntangledShift.Runtime.Inventory;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
	[Header("Panel references")]
	[SerializeField] private GameObject pauseMenuPanel;
	[SerializeField] private GameObject settingsMenuPanel;
	[SerializeField] private GameObject inventoryPanel;
	[SerializeField] private InventoryEvents _inventoryEvents;
	[SerializeField] private UIEvents _events;
	[SerializeField] private GameUIData _data;
	[SerializeField] private GameObject chestPanel;
	[SerializeField] private AudioClip _backgroundNoise;
	[SerializeField] private GameObject _hotbarPanel;
	[SerializeField] private GameObject _questPanel;

	[Header("Settings")]
	[SerializeField] private string mainMenuSceneName = "MainMenu";

	private bool isPaused = false;
	private Actions.UIActions _actions;

	void Awake()
	{
		if (AudioController.Instance)
		{
			AudioController.Instance.PlayMusic(_backgroundNoise);
		}
		_actions = new Actions().UI;
		_data.isQuestPanelOpen = false;
	}

	private void Update()
	{
		var keyboard = Keyboard.current;
		if (keyboard is null)
		{
			return;
		}

		if (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame)
		{
			TogglePause();
		}
	}

	private void OnEnable()
	{
		_events.OnInventoryOpen += OnInventoryOpen;
		_events.OnInventoryClose += OnInventoryClose;
		_actions.Enable();
		_actions.QuestPanelOpen.performed += ToggleQuestsPanel;
	}

	private void OnDisable()
	{
		_events.OnInventoryOpen -= OnInventoryOpen;
		_events.OnInventoryClose -= OnInventoryClose;
		_actions.Disable();
		_actions.QuestPanelOpen.performed -= ToggleQuestsPanel;
	}

	public void TogglePause()
	{
		if (_data.isChestOpen || _data.isQuestPanelOpen) return;

		if (isPaused)
		{
			ResumeGame();
			return;
		}

		PauseGame();
	}

	public void PauseGame()
	{
		_events.InvokePause();
		isPaused = true;
		pauseMenuPanel.SetActive(true);
		settingsMenuPanel.SetActive(false);
		inventoryPanel.SetActive(false);
		_hotbarPanel.SetActive(false);
		Time.timeScale = 0f;
	}

	public void ResumeGame()
	{
		_events.InvokeUnPause();
		Time.timeScale = 1f;
		isPaused = false;
		pauseMenuPanel.SetActive(false);
		settingsMenuPanel.SetActive(false);
		_hotbarPanel.SetActive(true);
	}

	public void OpenSettings()
	{
		settingsMenuPanel.SetActive(true);
		pauseMenuPanel.SetActive(false);
	}

	public void CloseSettings()
	{
		pauseMenuPanel.SetActive(true);
		settingsMenuPanel.SetActive(false);
	}

	public void OnMainMenu()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(mainMenuSceneName);
	}

	public void OnInventoryOpen()
	{
		if (pauseMenuPanel.activeSelf || settingsMenuPanel.activeSelf || _data.isQuestPanelOpen) return;
		inventoryPanel.SetActive(true);
		_inventoryEvents.InvokeOpen();
	}

	public void OnInventoryClose()
	{
		if (pauseMenuPanel.activeSelf || settingsMenuPanel.activeSelf || _data.isQuestPanelOpen) return;
		inventoryPanel.SetActive(false);
		_inventoryEvents.InvokeClose();
	}

	public void OnChestClose()
	{
		chestPanel.SetActive(false);
		_events.InvokeChestClose();
	}

	private void ToggleQuestsPanel(InputAction.CallbackContext context)
	{
		if (pauseMenuPanel.activeSelf || settingsMenuPanel.activeSelf || _data.isChestOpen || inventoryPanel.activeSelf) return;

		if (_questPanel.activeSelf)
		{
			_questPanel.SetActive(false);
			_events.InvokeQuestPanelClose();
		}

		else
		{
			_questPanel.SetActive(true);
			_events.InvokeQuestPanelOpen();
		}
	}
}