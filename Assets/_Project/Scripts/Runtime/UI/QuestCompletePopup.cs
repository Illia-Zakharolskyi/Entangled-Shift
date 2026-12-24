using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EntangledShift.Runtime.Quest
{
	public class QuestCompletePopup : MonoBehaviour
	{
		[Header("Refs")]
		[SerializeField] private GameObject _content;
		[SerializeField] private GameObject _popupPrefab;
		[SerializeField] private QuestEvents _events;

		[Header("Animation")]
		[SerializeField] private float _startScale = 0.94f;
		[SerializeField] private float _showDuration = 0.25f;
		[SerializeField] private float _holdDuration = 2.4f;
		[SerializeField] private float _hideDuration = 0.25f;
		[SerializeField] private Ease _showEase = Ease.OutCubic;
		[SerializeField] private Ease _hideEase = Ease.InCubic;

		private GameObject _popupPrefabCopy; // so we can change values e.g. remove button component not changing prefab in assets

		private void Awake()
		{
			foreach (Transform child in _content.transform)
			{
				Destroy(child.gameObject);
			}

			_popupPrefabCopy = Instantiate(_popupPrefab);
			_popupPrefabCopy.SetActive(false);

			Button btn = _popupPrefabCopy.GetComponentInChildren<Button>();
			if (btn != null) Destroy(btn);

			Image img = _popupPrefabCopy.GetComponentInChildren<Image>();
			SlotUI ui = _popupPrefabCopy.AddComponent<SlotUI>();

			ui.Image = img;
			if (img != null) img.raycastTarget = false;

			ui.Text = _popupPrefabCopy.GetComponentInChildren<TMP_Text>();

			if (_popupPrefabCopy.GetComponent<CanvasGroup>() == null)
			{
				_popupPrefabCopy.AddComponent<CanvasGroup>();
			}
		}

		private void OnEnable()
		{
			_events.OnQuestComplete += OnComplete;
		}

		private void OnDisable()
		{
			_events.OnQuestComplete -= OnComplete;
		}

		private void OnDestroy()
		{
			if (_popupPrefabCopy != null)
			{
				Destroy(_popupPrefabCopy);
			}
		}

		private void OnComplete(QuestData data)
		{
			GameObject obj = Instantiate(_popupPrefabCopy, _content.transform);
			obj.SetActive(true);

			SlotUI ui = obj.GetComponent<SlotUI>();
			ui.Image.sprite = data.QuestBackground;
			ui.Text.text = data.Name;

			AnimatePopup(obj);
		}

		private void AnimatePopup(GameObject obj)
		{
			CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();
			RectTransform rect = obj.GetComponent<RectTransform>();

			canvasGroup.alpha = 0f;
			canvasGroup.blocksRaycasts = false;
			canvasGroup.interactable = false;

			if (rect != null)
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
