using DG.Tweening;
using EntangledShift.Runtime.Inventory;
using EntangledShift.Runtime.Item;
using TMPro;
using UnityEngine;

namespace EntangledShift.Runtime.Quest
{
	public class ItemsAddPopup : MonoBehaviour
	{
		[Header("Refs")]
		[SerializeField] private GameObject _content;
		[SerializeField] private GameObject _popupPrefab;
		[SerializeField] private InventoryEvents _events;

		[Header("Animation")]
		[SerializeField] private float _startScale = 0.94f;
		[SerializeField] private float _showDuration = 0.25f;
		[SerializeField] private float _holdDuration = 2.4f;
		[SerializeField] private float _hideDuration = 0.25f;
		[SerializeField] private Ease _showEase = Ease.OutCubic;
		[SerializeField] private Ease _hideEase = Ease.InCubic;

		private void Awake()
		{
			foreach (Transform child in _content.transform)
			{
				Destroy(child.gameObject);
			}
		}

		private void OnEnable()
		{
			_events.OnItemAdd += OnItemAdd;
		}

		private void OnDisable()
		{
			_events.OnItemAdd -= OnItemAdd;
		}

		private void OnItemAdd(ItemData data, int amount)
		{
			GameObject obj = Instantiate(_popupPrefab, _content.transform);
			obj.SetActive(true);

			if (!obj.TryGetComponent(out SlotUI ui)) return;

			if (ui.Image != null) ui.Image.sprite = data.Icon;
			if (ui.Text != null) ui.Text.text = amount.ToString();

			var nameText = obj.transform.Find("Name")?.GetComponent<TMP_Text>();
			if (nameText != null) nameText.text = data.ShowName;

			AnimatePopup(obj);
		}


		private void AnimatePopup(GameObject obj)
		{
			if (!obj.TryGetComponent(out CanvasGroup canvasGroup))
			{
				canvasGroup = obj.AddComponent<CanvasGroup>();
			}

			canvasGroup.alpha = 0f;
			canvasGroup.blocksRaycasts = false;
			canvasGroup.interactable = false;

			if (obj.TryGetComponent(out RectTransform rect))
			{
				rect.localScale = Vector3.one * _startScale;
			}

			Sequence seq = DOTween.Sequence();
			seq.SetLink(obj, LinkBehaviour.KillOnDestroy);

			seq.Append(canvasGroup.DOFade(1f, _showDuration).SetEase(Ease.OutQuad));
			if (rect != null)
			{
				seq.Join(rect.DOScale(1f, _showDuration).SetEase(_showEase));
			}

			seq.AppendInterval(_holdDuration);

			seq.Append(canvasGroup.DOFade(0f, _hideDuration).SetEase(_hideEase));
			if (rect != null)
			{
				seq.Join(rect.DOScale(_startScale, _hideDuration).SetEase(_hideEase));
			}

			seq.OnComplete(() => Destroy(obj));
		}

	}
}
