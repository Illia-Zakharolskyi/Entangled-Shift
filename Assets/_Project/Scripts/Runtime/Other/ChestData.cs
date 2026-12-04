using TMPro;
using UnityEngine;

namespace EntangledShift.Runtime.Item
{
    public class ChestData : MonoBehaviour
    {
        [SerializeField] public GameObject ChestPanel;
        [SerializeField] public Transform slotsParent;
        [SerializeField] public GameObject HammerHint;
        [HideInInspector] public TMP_Text HammerTMP;

        void Start()
        {
            if (!HammerHint.TryGetComponent<TMP_Text>(out HammerTMP))
            {
                Debug.LogWarning("HammerHint has not been assigned");
            }
        }
    }
}
