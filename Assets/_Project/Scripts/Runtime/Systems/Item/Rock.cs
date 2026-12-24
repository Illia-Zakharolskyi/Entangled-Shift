using DG.Tweening;
using EntangledShift.Runtime.Bootstrap;
using EntangledShift.Runtime.Item;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Rock : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _distance;
    [SerializeField] private BreakTool _type;
    [SerializeField] private int _damage;
    [SerializeField] private LayerMask _breakLayer;
    [SerializeField] private float _cooldownTime = 1f;

    [Header("Animation Settings")]
    [SerializeField] private float _punchScale = 0.15f;
    [SerializeField] private float _punchDuration = 0.16f;

    private Camera _cam;
    private Tween _hitTween;
    private GameObject _cooldownRoot;
    private Image _cooldownFiller;

    private bool _underCooldown;
    private static float _timer;

    private void Awake()
    {
        _cam = Camera.main;
        GameData data = FindAnyObjectByType<GameData>();

        _cooldownRoot = data.CooldownRoot;
        _cooldownFiller = data.CooldownFiller;
    }

    private void OnEnable()
    {
        if (_timer > 0) StartCoroutine(CooldownRoutine(_timer));
    }

    private void Update()
    {
        bool isHit = true;
        Ray ray = _cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, _distance, _breakLayer))
        {
            isHit = false;
        }
        IBreakable breakable = null;
        if (hit.transform != null) breakable = hit.transform.GetComponentInParent<IBreakable>();

        if (breakable == null)
        {
            return;
        }

        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame || _underCooldown)
            return;

        if (!isHit) return;

        StartCoroutine(CooldownRoutine(_cooldownTime));

        if (breakable.BreakTool != _type)
        {
            return;
        }

        if (AudioController.Instance != null && breakable.HitSound != null)
        {
            AudioController.Instance.PlayOneShotSFXSound(breakable.HitSound);
        }

        if (breakable.HitParticlePrefab != null)
        {
            Quaternion rot = hit.normal != Vector3.zero
                ? Quaternion.LookRotation(hit.normal)
                : Quaternion.identity;

            GameObject go = Instantiate(breakable.HitParticlePrefab, hit.point, rot);
            Destroy(go, go.GetComponent<ParticleSystem>().main.duration);
        }

        PlayHitAnimation(hit.transform);

        if (breakable.DealDamage(_damage, hit.point))
        {
            breakable.OnBreak();
        }
    }

    private void PlayHitAnimation(Transform target)
    {
        if (target == null) return;

        _hitTween?.Kill();
        target.localScale = Vector3.one;

        _hitTween = target
            .DOPunchScale(Vector3.one * _punchScale, _punchDuration, vibrato: 6, elasticity: 0.6f)
            .SetEase(Ease.OutQuad)
            .SetLink(target.gameObject);
    }

    private void OnDestroy()
    {
        if (_cooldownRoot != null) _cooldownRoot.SetActive(false);
        _hitTween?.Kill();
    }

    private IEnumerator CooldownRoutine(float timer)
    {
        _underCooldown = true;
        _cooldownRoot.SetActive(true);

        _timer = timer;
        while (_timer > 0)
        {
            _cooldownFiller.fillAmount = _timer > 0 ? _timer / _cooldownTime : 0;
            _timer -= Time.unscaledDeltaTime;
            yield return null;
        }
        _underCooldown = false;
        _cooldownRoot.SetActive(false);
    }
}
