using TMPro;
using UnityEngine;

namespace EntangledShift.Runtime.Item
{
    public class ItemDetector : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private LayerMask _detectableMask;
        [SerializeField] private float _distance;

        [Header("References")]
        [SerializeField] private GameObject _itemInfoObject;
        [SerializeField] private TMP_Text _itemInfoText;
        [SerializeField] private Camera _camera;

        private Vector2 _point = new Vector2(0.5f, 0.5f);

        void Update()
        {
            Ray ray = _camera.ViewportPointToRay(_point);
            if (!Physics.Raycast(ray, out RaycastHit hit, _distance, _detectableMask))
            {
                _itemInfoObject.SetActive(false);
                return;
            }

            IMessageable messageable = null;
            messageable = hit.transform.gameObject.GetComponent<IMessageable>();
            if (messageable == null) messageable = hit.transform.root.gameObject.GetComponentInParent<IMessageable>();
            if (messageable == null)
            {
                _itemInfoObject.SetActive(false);
                return;
            }

            _itemInfoObject.SetActive(true);
            _itemInfoObject.transform.position = hit.point;
            _itemInfoObject.transform.LookAt(_camera.transform);
            _itemInfoObject.transform.Rotate(0f, 180f, 0f);
            _itemInfoText.text = messageable.GetMessage();
        }
    }

    public interface IMessageable
    {
        public string GetMessage();
    }
}