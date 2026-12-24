using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EntangledShift.Runtime.Quest
{
	public class Quest : MonoBehaviour
	{
		public QuestEvents Events;
		public QuestData Data;

		public bool isCompleted = false;

		private Button _btn;

		public void Init(QuestEvents events, QuestData data)
		{
			Events = events;
			Data = data;
			GetComponentInChildren<Image>().sprite = Data.QuestBackground;
			GetComponentInChildren<TMP_Text>().text = Data.Name;
			_btn = GetComponentInChildren<Button>();
			_btn.onClick.AddListener(InvokeQuestOpen);
		}

		private void OnEnable()
		{
			if (_btn == null) return;
			_btn.onClick.AddListener(InvokeQuestOpen);
		}

		private void OnDisable()
		{
			_btn.onClick.RemoveListener(InvokeQuestOpen);
		}

		private void InvokeQuestOpen()
		{
			Events.InvokeQuestOpen(Data);
		}
	}
}
