using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace EntangledShift.Runtime.UI
{
	public class InvalidOperationMessageService : MonoBehaviour
	{
		private class AnimationablePair
		{
			public AnimationablePair(Sequence seq, CanvasGroup group, RectTransform transform)
			{
				Sequence = seq;
				Group = group;
				Transform = transform;
			}

			public Sequence Sequence;
			public CanvasGroup Group;
			public RectTransform Transform;
		}

		[Header("Animation Settings")]
		[SerializeField] private float _showDuration = 0.2f;
		[SerializeField] private float _holdDuration = 1.6f;
		[SerializeField] private float _hideDuration = 0.25f;
		[SerializeField] private float _startScale = 0.92f;

		private readonly Dictionary<TMP_Text, AnimationablePair> _animationMap = new();

		public void Animate(TMP_Text tmpText, string message)
		{
			if (!_animationMap.ContainsKey(tmpText))
			{
				_animationMap.Add(tmpText, new AnimationablePair(null,
					tmpText.gameObject.AddComponent<CanvasGroup>(), tmpText.gameObject.GetComponent<RectTransform>()));

				_animationMap[tmpText].Group.blocksRaycasts = false;
				_animationMap[tmpText].Group.interactable = false;

			}

			_animationMap[tmpText].Sequence?.Kill();
			_animationMap[tmpText].Sequence = DOTween.Sequence();
			_animationMap[tmpText].Sequence.SetLink(tmpText.gameObject, LinkBehaviour.KillOnDestroy);

			tmpText.gameObject.SetActive(true);
			tmpText.text = message;

			_animationMap[tmpText].Group.alpha = 0;
			_animationMap[tmpText].Transform.localScale = Vector3.one * _startScale;

			_animationMap[tmpText].Sequence.Append(_animationMap[tmpText].Group
				.DOFade(1f, _hideDuration).SetEase(Ease.OutQuad));

			_animationMap[tmpText].Sequence.Append(_animationMap[tmpText].Transform
				.DOScale(1f, _showDuration).SetEase(Ease.OutBack));

			_animationMap[tmpText].Sequence.AppendInterval(_holdDuration);

			_animationMap[tmpText].Sequence.Append(_animationMap[tmpText].Group
				.DOFade(0f, _hideDuration).SetEase(Ease.InQuad));

			_animationMap[tmpText].Sequence.Join(_animationMap[tmpText].Transform
				.DOScale(_startScale, _hideDuration).SetEase(Ease.InQuad));

			_animationMap[tmpText].Sequence.OnComplete(() =>
			{
				tmpText.gameObject.SetActive(false);
			});
		}

		private void OnDisable()
		{
			foreach (AnimationablePair pair in _animationMap.Values)
			{
				pair.Sequence?.Kill();
			}
		}
	}
}
