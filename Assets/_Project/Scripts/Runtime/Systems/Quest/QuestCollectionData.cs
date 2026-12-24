using EntangledShift.Runtime.Item;
using System;
using UnityEngine;

namespace EntangledShift.Runtime.Quest
{
	[CreateAssetMenu(fileName = "Collection Quest", menuName = "Scriptable Objects/Collection Quest")]
	public class QuestCollectionData : QuestData
	{
		[Serializable]
		public struct ItemStruct
		{
			public ItemStruct(ItemData data, int requiredAmount, int currentAmount)
			{
				Data = data;
				Amount = requiredAmount;
				CurrentAmount = currentAmount;
			}

			public ItemData Data;
			public int Amount;
			[HideInInspector] public int CurrentAmount;
		}

		public void Reset()
		{
			for (int index = 0; index < ItemsToCollect.Length; index++)
			{
				ItemsToCollect[index] = new ItemStruct(ItemsToCollect[index].Data, ItemsToCollect[index].Amount, 0);
			}
		}

		[Header("Settings")]
		[field: SerializeField] public ItemStruct[] ItemsToCollect { get; private set; }
		[field: SerializeField] public ItemStruct[] Reward { get; private set; }
	}
}
