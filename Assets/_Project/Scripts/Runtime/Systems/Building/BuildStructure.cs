using DG.Tweening;
using EntangledShift.Runtime.Inventory;
using EntangledShift.Runtime.Item;
using UnityEngine;

namespace EntangledShift.Runtime.Building
{
    //TODO to simpify this: create children for specidic logic because now there is too much unnecessary stuff for basic class
    public class BuildStructure : MonoBehaviour, IDestroyable
    {
        [Header("References")]
        [field: SerializeField] protected InventoryEvents _events;
        [field: SerializeField] public BuildableItemData Data { get; private set; }

        [Header("Settings")]
        [Tooltip("Already assigned as ShowName of data(BuildableItemData): not necessarily to assign by hand(only if you want different name than data variable ShowName)")]
        public string Name { get; protected set; }
        // to know if that is a wall: used in foundation triangle
        [field: SerializeField] public StructureType Type { get; private set; }
        // for ceilng placement handlers
        [field: SerializeField] public StructureShape Shape { get; private set; }
        // for ceiling placement handlers
        public bool IsWallBuilt;

        protected virtual void Awake()
        {
            Name = Data.ShowName;
        }
        public virtual void Destroy()
        {
            _events.InvokeItemAdd(Data, 1);
            Destroy(gameObject.transform.root.gameObject);
        }
        public virtual void AnimateDestroy(float duration, float dropHeight, int itemCount = 1)
        {
            BuildStructure structure = GetComponentInChildren<BuildStructure>();
            if (structure == null) structure = GetComponent<BuildStructure>();
            if (structure == null) return;

            Transform structureTransform = structure.transform;
            int childCount = structureTransform.childCount;
            if (childCount == 0)
            {
                _events.InvokeItemAdd(Data, itemCount);
                Destroy(gameObject);
                return;
            }

            float pieceDuration = duration * 0.5f;
            float delayStep = (duration - pieceDuration) / Mathf.Max(1, childCount - 1);

            Sequence destroySequence = DOTween.Sequence();
            int stepIndex = 0;

            for (int i = childCount - 1; i >= 0; i--)
            {
                Transform piece = structureTransform.GetChild(i);

                Vector3 startPos = piece.localPosition;
                Vector3 targetPos = startPos - Vector3.up * dropHeight;

                float startTime = stepIndex * delayStep;
                stepIndex++;

                destroySequence.Insert(startTime, piece.DOScale(Vector3.zero, pieceDuration).SetEase(Ease.InBack));
                destroySequence.Insert(startTime, piece.DOLocalMove(targetPos, pieceDuration).SetEase(Ease.InQuad));
            }

            destroySequence
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    _events.InvokeItemAdd(Data, itemCount);
                    Destroy(gameObject);
                });
        }

        public string GetMessage()
        {
            return $"{Data.ShowName}\n---------\n{Data.Description}";
        }
    }

    public enum StructureType
    {
        Common, // if structure doesn't need it
        Wall
    }
}
