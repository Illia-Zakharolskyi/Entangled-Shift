using EntangledShift.Runtime.Inventory;
using UnityEngine;

namespace EntangledShift.Runtime.Item
{
	[RequireComponent(typeof(BoxCollider))]
	public class WorldItem : MonoBehaviour, IPickupInteractable
	{
		public ItemData Data { get; private set; }
		public int Amount { get; private set; }

		[SerializeField] private InventoryEvents _events;

		public void Init(ItemData data, int amount, InventoryEvents events)
		{
			Data = data;
			Amount = amount;
			_events = events;
		}

		public string GetMessage()
		{
			return $"{Data.ShowName}\n'E' to pick up";
		}

		public void MainInteract()
		{
			_events.InvokeItemAdd(Data, Amount);

			Destroy(this.gameObject);
		}

		public IPickupInteractable.Pair GetInfo()
		{
			return new IPickupInteractable.Pair(Data, Amount);
		}
	}

	public interface IMainInteractable : IMessageable
	{
		void MainInteract();
	}

	public interface IPickupInteractable : IMainInteractable
	{
		public readonly struct Pair
		{
			public Pair(ItemData data, int amount)
			{
				Data = data;
				Amount = amount;
			}

			public readonly ItemData Data;
			public readonly int Amount;
		}

		Pair GetInfo();
	}

	public interface IItemContainer
	{
		InventorySlot GetSlot(int index);
		void UpdateSlot(int index);
		void RemoveItemIndex(int index);
	}
}