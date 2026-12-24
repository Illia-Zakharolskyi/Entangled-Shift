using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EntangledShift
{
	public class SlotUI : MonoBehaviour
	{
		[SerializeField] public Image Image;
		[SerializeField] public TMP_Text Text;
		[SerializeField] public TMP_Text Name; // if name needed(e.g. Item Add Popup)
	}
}
