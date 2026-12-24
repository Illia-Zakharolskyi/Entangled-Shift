using EntangledShift.Runtime.Inventory;
using EntangledShift.Runtime.Item;
using System.Collections.Generic;
using UnityEngine;

namespace EntangledShift.Runtime.Quest
{
	[CreateAssetMenu(fileName = "Quests", menuName = "Scriptable Objects/Quests")]
	public class QuestDatabase : ScriptableObject
	{
		[Header("Refs")]
		[SerializeField] private QuestEvents _events;
		[SerializeField] private InventoryEvents _inventoryEvents;

		public List<QuestData> Quests { get; private set; } = new();
		private bool _isCheckingQuests;

		public void OnEnable()
		{
			_events.OnQuestAdd += OnQuestAdd;
			_events.OnQuestRemove += OnQuestRemove;
			_inventoryEvents.OnItemAdd += OnQuestsCheck;
			_events.OnQuestComplete += OnQuestRemove;
		}

		private void OnDisable()
		{
			_events.OnQuestAdd -= OnQuestAdd;
			_events.OnQuestRemove -= OnQuestRemove;
			_inventoryEvents.OnItemAdd -= OnQuestsCheck;
			_events.OnQuestComplete -= OnQuestRemove;
		}

		void OnQuestAdd(QuestData data)
		{
			if (!Quests.Contains(data))
			{
				Quests.Add(data);
			}
		}

		void OnQuestRemove(QuestData data)
		{
			if (Quests.Contains(data))
			{
				Quests.Remove(data);
			}
		}

		void OnQuestsCheck(ItemData itemAdded, int amount)
		{
			if (_isCheckingQuests) return;
			_isCheckingQuests = true;

			// try-finally to prevent infinity method calls because we invoke event called 
			// "InvokeItemAdd" but this method is subscribed to this event
			try
			{
				List<QuestCollectionData> completedQuests = null;

				foreach (var item in Quests)
				{
					if (item.Type != QuestType.Collection) continue;
					QuestCollectionData data = (QuestCollectionData)item;

					bool found = false;
					bool allCollected = true;

					for (int index = 0; index < data.ItemsToCollect.Length; index++)
					{
						QuestCollectionData.ItemStruct str = data.ItemsToCollect[index];

						if (str.Data.Id == itemAdded.Id)
						{
							int newAmount = str.CurrentAmount + amount;
							str = new QuestCollectionData.ItemStruct(str.Data, str.Amount, newAmount);
							data.ItemsToCollect[index] = str;
							found = true;
						}

						if (str.CurrentAmount < str.Amount)
						{
							allCollected = false;
						}
					}

					if (found && allCollected)
					{
						completedQuests ??= new List<QuestCollectionData>();
						completedQuests.Add(data);
					}
				}

				if (completedQuests != null)
				{
					foreach (var data in completedQuests)
					{
						_events.InvokeQuestComplete(data);
					}
				}
			}
			finally
			{
				_isCheckingQuests = false;
			}
		}
	}
}
