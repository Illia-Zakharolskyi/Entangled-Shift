using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EntangledShift.Runtime.Item
{
    public class GameData : MonoBehaviour
    {
        [SerializeField] public GameObject ChestPanel;
        [SerializeField] public Transform slotsParent;
        [SerializeField] public GameObject HammerHint;
        [HideInInspector] public TMP_Text HammerTMP;
        [SerializeField] public Terrain _terrain;
        [SerializeField] public GameObject _message;
        [SerializeField] public TMP_Text _messageText;
        [SerializeField] public GameObject CooldownRoot;
        [SerializeField] public Image CooldownFiller;

        void Start()
        {
            if (!HammerHint.TryGetComponent<TMP_Text>(out HammerTMP))
            {
                Debug.LogWarning("HammerHint has not been assigned");
            }
        }
    }
}
