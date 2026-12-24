using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EntangledShift.Runtime.Quest
{
	public class ActiveQuestTracker : MonoBehaviour
	{
		[Header("Refs")]
		[SerializeField] private GameObject _questTrackPanel;
		[SerializeField] private TMP_Text _activeQuestName;
		[SerializeField] private Image _activeQuestBackground;
		[SerializeField] private QuestEvents _events;
		[SerializeField] private GameObject _questPanel;
		[SerializeField] private TMP_Text _visibilityArrowText;
		[SerializeField] private GameObject _visibilityArrow;

		[Header("Refs")]
		[SerializeField] private string _visibilityTrueString = "▼";
		[SerializeField] private string _visibilityFalseString = "▲";

		private QuestData _currentQuestData;

		private void OnEnable()
		{
			_events.OnQuestTrack += OnQuestTrack;
			_events.OnQuestTrackRemove += OnQuestTrackRemove;
		}

		private void OnDisable()
		{
			_events.OnQuestTrack -= OnQuestTrack;
			_events.OnQuestTrackRemove -= OnQuestTrackRemove;
		}

		private void OnQuestTrack(QuestData data)
		{
			if (_questPanel.activeInHierarchy) return;
			_visibilityArrow.SetActive(true);
			_questTrackPanel.SetActive(true);

			_currentQuestData = data;
			_activeQuestName.text = data.Name;
			_activeQuestBackground.sprite = data.QuestBackground;
		}

		public void OnQuestTrackRemove()
		{
			_questTrackPanel.SetActive(false);
			_visibilityArrow.SetActive(false);

			_currentQuestData = null;
		}

		// called in "OnClick" Section in VisibilityArrow button
		public void OnVisibilityChange()
		{
			_questTrackPanel.SetActive(!_questTrackPanel.activeSelf);
			_visibilityArrowText.text = _questTrackPanel.activeSelf ? _visibilityTrueString : _visibilityFalseString;
		}
	}
}
