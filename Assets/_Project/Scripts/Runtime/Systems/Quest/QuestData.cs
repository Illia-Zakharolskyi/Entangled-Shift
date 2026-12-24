using UnityEngine;

namespace EntangledShift.Runtime.Quest
{
	[CreateAssetMenu(fileName = "Quest", menuName = "Scriptable Objects/Quest")]
	public class QuestData : ScriptableObject
	{
		[Header("Basic Quest Data")]
		[field: SerializeField] public string Name { get; private set; }
		[field: SerializeField] public string Id { get; private set; }
		[field: SerializeField] public QuestType Type { get; private set; }
		[field: SerializeField] public string Description { get; private set; }
		[field: SerializeField] public Sprite QuestBackground { get; private set; }
	}

	public enum QuestType
	{
		Nothing,
		Collection
	}
}
