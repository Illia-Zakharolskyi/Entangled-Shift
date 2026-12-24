using EntangledShift.Runtime.Inventory;
using EntangledShift.Runtime.UI;
using UnityEngine;

namespace EntangledShift.Runtime.Item
{
	public class ItemInteractor : MonoBehaviour
	{
		[SerializeField] private float _distance = 5f;
		[SerializeField] private Camera _mainCamera;
		[SerializeField] private LayerMask _mask;
		[SerializeField] private TMPro.TMP_Text _message;
		[SerializeField] private InvalidOperationMessageService _messageService;
		[SerializeField] private InventorySystem _system;

		private Vector3 _point;

		void Start()
		{
			_point = new Vector3(0.5f, 0.5f, 0);
		}

		private void Update()
		{
			Ray ray = _mainCamera.ViewportPointToRay(_point);

			if (Physics.Raycast(ray, out RaycastHit hit, _distance, _mask))
			{
				IMainInteractable mainInteractable = hit.transform.root.GetComponentInChildren<IMainInteractable>();
				if (mainInteractable != null)
				{
					if (Input.GetKeyDown(KeyCode.E))
					{
						/*now there is a problem. "AddItem" adds items when it can,
						 but for example, if we cant put just the last item, it won't return 
						 EndOperation.Success, and because of this, almost all of the amount is added
						 to the inventory, but we won't destroy it becazse of the return after message*/
						if (mainInteractable is IPickupInteractable)
						{
							IPickupInteractable.Pair pair = (mainInteractable as IPickupInteractable).GetInfo();
							if (_system.Model.AddItem(pair.Data, pair.Amount) != Inventory.Inventory.EndOperation.Success)
							{
								_messageService.Animate(_message, "Not enough inventory space");
								return;
							}
						}

						mainInteractable.MainInteract();
					}
				}
				else
				{
				}
			}
			else
			{
			}
		}
	}
}