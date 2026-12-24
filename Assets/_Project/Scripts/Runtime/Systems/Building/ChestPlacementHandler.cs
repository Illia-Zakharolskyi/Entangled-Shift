
using UnityEngine;

namespace EntangledShift.Runtime.Building
{

    public class ChestPlacementHandler : PlacementHandler
    {
        Camera _cam;
        private Vector3 _direction;

        protected override void Awake()
        {
            base.Awake();
            _cam = Camera.main;
        }
        public override bool CanPlace(RaycastHit hit)
        {
            //'Todo': idk, add logic but i don't see a reason for that(Layers already doing their jobs for this one)
            _targetSocket = null;
            return true;
        }

        public override void UpdatePreview(GameObject itemPreview, RaycastHit hit, bool canPlace)
        {
            UpdatePreviewColor(canPlace);
            itemPreview.transform.position = hit.point;
            _direction = _cam.transform.position - itemPreview.transform.position;
            _direction.y = 0; // Keep the preview upright

            // Rotate the preview to face the camera
            if (_direction.sqrMagnitude > 0.001f)
            {
                // if you ask yourself, why -_direction? Idk. But I guess something is wrong with prefab rotation or something, but it works so ¯\_(ツ)_/¯
                itemPreview.transform.rotation = Quaternion.LookRotation(-_direction);
            }
        }

        public override void Build(Vector3 position, Quaternion rotation)
        {
            GameObject obj = Instantiate(_data.BuildPrefab, position, Quaternion.identity);
            obj.transform.rotation = Quaternion.LookRotation(-_direction);
            Animate(obj, 0.5f, 0.25f);
        }
    }
}