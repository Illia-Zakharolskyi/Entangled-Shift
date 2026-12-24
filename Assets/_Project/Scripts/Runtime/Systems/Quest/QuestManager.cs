using EntangledShift.Runtime.Inventory;
using EntangledShift.Runtime.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EntangledShift.Runtime.Quest
{
	public class QuestManager : MonoBehaviour
	{
		[Header("Quests List/General")]
		[SerializeField] private Transform _questsRoot;
		[SerializeField] private QuestEvents _events;
		[SerializeField] private GameObject _QuestPrefab;
		[SerializeField] private QuestDatabase _dataBase;
		[SerializeField] private QuestCollectionData _data;
		[SerializeField] private List<QuestData> _startQuests;
		[SerializeField] private Color _notEnoughResourcesColor;
		[SerializeField] private UIEvents _uiEvents;
		[SerializeField] private InventorySystem _system;
		[SerializeField] private InventoryEvents _inventoryEvents;
		[SerializeField] private GameObject _buttonClaim;
		[SerializeField] private GameObject _cantClaimMessage;
		private TMP_Text _cantClaimMessageTMP;
		[SerializeField] private InvalidOperationMessageService _messageService;

		[Header("Tracker")]
		[SerializeField] private Image _trackerImage;
		[SerializeField] private ActiveQuestTracker _tracker;
		[SerializeField] private Color _activeTrackColor;
		[SerializeField] private Color _inactiveTrackColor;

		[Header("General Panel Refs")]
		[SerializeField] private TMP_Text _name;
		[SerializeField] private TMP_Text _description;
		[SerializeField] private GameObject _contentSlotPrefab;

		[Header("Collection Quest Panels/Contents")]
		[SerializeField] private GameObject _collectionQuestPanel;
		[SerializeField] private GameObject _collectionRequirementsContent;
		[SerializeField] private GameObject _collectionRewardContent;

		private QuestData _currentQuest = null;
		private QuestData _currenttrackQuest = null;
		private Dictionary<string, GameObject> _questsMap = new();
		private List<string> _questsCompleted = new();

		private string _startTitle;
		private string _startDescription;

		void Start()
		{
			foreach (Transform child in _questsRoot)
			{
				Destroy(child.gameObject);
			}
			foreach (QuestData quest in _startQuests)
			{
				_events.InvokeQuestAdd(quest);
			}
			_data.Reset();
			_startTitle = _name.text;
			_startDescription = _description.text;
			_cantClaimMessageTMP = _cantClaimMessage.GetComponent<TMP_Text>();
			if (_cantClaimMessageTMP == null)
			{
				Debug.LogError("hahaha", this);
			}
		}

		private void OnEnable()
		{
			_tracker.OnQuestTrackRemove();
			_events.OnQuestOpen += OnQuestOpen;
			_events.OnQuestAdd += OnQuestAdd;
			_events.OnQuestRemove += OnQuestRemove;
			_events.OnQuestComplete += OnQuestComplete;
			_uiEvents.OnQuestPanelClose += OnClose;
		}

		private void OnDisable()
		{
			_events.OnQuestOpen -= OnQuestOpen;
			_events.OnQuestAdd -= OnQuestAdd;
			_events.OnQuestRemove -= OnQuestRemove;
			_uiEvents.OnQuestPanelClose -= OnClose;
			_events.OnQuestComplete -= OnQuestComplete;
		}

		void OnQuestOpen(QuestData newQuest)
		{
			if (newQuest != _currenttrackQuest) _trackerImage.color = _inactiveTrackColor;
			else _trackerImage.color = _activeTrackColor;

			if (newQuest.Type == QuestType.Collection) AssignCollectionPanel(newQuest);
			else _collectionQuestPanel.SetActive(false);

			if (_questsCompleted.Contains(newQuest.Id)) _buttonClaim.SetActive(true);
			else _buttonClaim.SetActive(false);

			_currentQuest = newQuest;
			_name.text = newQuest.Name;
			_description.text = newQuest.Description;
		}

		void OnQuestAdd(QuestData data)
		{
			GameObject quest = Instantiate(_QuestPrefab, _questsRoot);
			_questsMap.Add(data.Id, quest);
			quest.AddComponent<Quest>();
			quest.GetComponent<Quest>().Init(_events, data);
		}

		void OnQuestRemove(QuestData quest)
		{
			Destroy(_questsMap[quest.Id]);
			_questsMap.Remove(quest.Id);
		}

		// called in "OnClick" Section in Tracker
		public void OnQuestTrack()
		{
			if (_currentQuest == null) return;

			if (_currenttrackQuest == _currentQuest)
			{
				_events.InvokeQuestTrackRemove();
				_currenttrackQuest = null;
				_trackerImage.color = _inactiveTrackColor;
				return;
			}

			_currenttrackQuest = _currentQuest;
			_trackerImage.color = _activeTrackColor;
			_events.InvokeQuestTrack(_currentQuest);
		}

		private void ResetPanel()
		{
			_name.text = _startTitle;
			_description.text = _startDescription;
			_trackerImage.color = _inactiveTrackColor;
		}

		private void OnQuestComplete(QuestData data)
		{
			_questsCompleted.Add(data.Id);
		}

		private void AssignCollectionPanel(QuestData data)
		{
			QuestCollectionData collectionData = (QuestCollectionData)data;

			ClearCollectionPanel();
			_collectionQuestPanel.SetActive(true);

			foreach (QuestCollectionData.ItemStruct str in collectionData.ItemsToCollect)
			{
				GameObject obj = Instantiate(_contentSlotPrefab, _collectionRequirementsContent.transform);
				SlotUI ui = obj.GetComponent<SlotUI>();
				ui.Image.sprite = str.Data.Icon;
				FormatTextAmount(str.CurrentAmount, ui.Text, str);
			}
			foreach (QuestCollectionData.ItemStruct str in collectionData.Reward)
			{
				GameObject obj = Instantiate(_contentSlotPrefab, _collectionRewardContent.transform);
				SlotUI ui = obj.GetComponent<SlotUI>();
				ui.Image.sprite = str.Data.Icon;
				ui.Text.text = str.Amount.ToString();
			}
		}

		private void ClearCollectionPanel()
		{
			foreach (Transform child in _collectionRequirementsContent.transform)
			{
				Destroy(child.gameObject);
			}
			foreach (Transform child in _collectionRewardContent.transform)
			{
				Destroy(child.gameObject);
			}
		}

		private void FormatTextAmount(int currentAmount, TMP_Text text, QuestCollectionData.ItemStruct str)
		{
			text.color = _notEnoughResourcesColor;
			text.text = $"{currentAmount}/{str.Amount}";
		}

		public void OnClose()
		{
			if (_currenttrackQuest) _events.InvokeQuestTrack(_currenttrackQuest);
			if (_buttonClaim) _buttonClaim.SetActive(false);
		}

		public void OnClaimClicked()
		{
			switch (_currentQuest)
			{
				case QuestCollectionData:
					CollectionQuestGetReward((QuestCollectionData)_currentQuest);
					break;
				default:
					Debug.LogError($"{this.name} doesn't have switch case for quest of this type: {_currentQuest.GetType()}", this);
					break;
			}
		}

		private void CollectionQuestGetReward(QuestCollectionData collectionData)
		{
			if (_system.GetEmptySlots() < collectionData.Reward.Length)
			{
				ShowCantClaimMessage("Not enough inventory space!");
				return;
			}

			foreach (var str in collectionData.Reward)
			{
				_inventoryEvents.InvokeItemAdd(str.Data, str.Amount);
			}

			_events.InvokeQuestRemove(collectionData);
			_collectionQuestPanel.SetActive(false);
			_currentQuest = null;
			ResetPanel();
		}

		private void ShowCantClaimMessage(string message) // with animation and stuff
		{
			_messageService.Animate(_cantClaimMessageTMP, message);
			/*if (_cantClaimMessage == null) return;

			if (_cantClaimMessage.TryGetComponent(out TMP_Text text))
			{
				text.text = message;
			}

			if (_cantClaimCanvasGroup == null && !_cantClaimMessage.TryGetComponent(out _cantClaimCanvasGroup))
			{
				_cantClaimCanvasGroup = _cantClaimMessage.AddComponent<CanvasGroup>();
			}

			_cantClaimCanvasGroup.blocksRaycasts = false;
			_cantClaimCanvasGroup.interactable = false;

			_cantClaimSequence?.Kill();
			_cantClaimMessage.SetActive(true);
			_cantClaimCanvasGroup.alpha = 0f;

			RectTransform rect = _cantClaimMessage.GetComponent<RectTransform>();
			if (rect != null)
			{
				rect.localScale = Vector3.one * _cantClaimStartScale;
			}

			_cantClaimSequence = DOTween.Sequence();
			_cantClaimSequence.SetLink(_cantClaimMessage, LinkBehaviour.KillOnDestroy);

			_cantClaimSequence.Append(_cantClaimCanvasGroup.DOFade(1f, _cantClaimShowDuration).SetEase(Ease.OutQuad));
			if (rect != null)
			{
				_cantClaimSequence.Join(rect.DOScale(1f, _cantClaimShowDuration).SetEase(Ease.OutBack));
			}

			_cantClaimSequence.AppendInterval(_cantClaimHoldDuration);

			_cantClaimSequence.Append(_cantClaimCanvasGroup.DOFade(0f, _cantClaimHideDuration).SetEase(Ease.InQuad));
			if (rect != null)
			{
				_cantClaimSequence.Join(rect.DOScale(_cantClaimStartScale, _cantClaimHideDuration).SetEase(Ease.InQuad));
			}

			_cantClaimSequence.OnComplete(() =>
			{
				if (_cantClaimMessage != null)
				{
					_cantClaimMessage.SetActive(false);
				}
			});*/
		}
	}
}
