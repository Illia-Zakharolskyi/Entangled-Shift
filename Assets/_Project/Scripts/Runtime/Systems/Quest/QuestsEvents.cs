using System;
using UnityEngine;

namespace EntangledShift.Runtime.Quest
{
	[CreateAssetMenu(fileName = "QuestsEvents", menuName = "Scriptable Objects/QuestsEvents")]
	public class QuestEvents : ScriptableObject
	{
		public event Action<QuestData> OnQuestAdd;
		public event Action<QuestData> OnQuestRemove;
		public event Action<QuestData> OnQuestOpen;
		public event Action<QuestData> OnQuestTrack;
		public event Action OnQuestTrackRemove;
		public event Action<QuestData> OnQuestComplete;

		public void InvokeQuestAdd(QuestData data) => OnQuestAdd?.Invoke(data);
		public void InvokeQuestRemove(QuestData data) => OnQuestRemove?.Invoke(data);
		public void InvokeQuestOpen(QuestData data) => OnQuestOpen?.Invoke(data);
		public void InvokeQuestTrack(QuestData data) => OnQuestTrack?.Invoke(data);
		public void InvokeQuestTrackRemove() => OnQuestTrackRemove?.Invoke();
		public void InvokeQuestComplete(QuestData data) => OnQuestComplete?.Invoke(data);
	}
}
