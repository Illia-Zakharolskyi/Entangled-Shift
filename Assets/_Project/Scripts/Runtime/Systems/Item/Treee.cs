using EntangledShift.Runtime.Inventory;
using UnityEngine;

namespace EntangledShift.Runtime.Item
{
    public class Treee : MonoBehaviour, IBreakable
    {
        [field: SerializeField] public BreakTool BreakTool { get; private set; }
        [field: SerializeField] public AudioClip HitSound { get; private set; }
        [field: SerializeField] public GameObject HitParticlePrefab { get; private set; }

        [SerializeField] private int _HP;
        [SerializeField] private ItemData _dataToDropPerHit;
        [SerializeField] private int _amountToDropPerHit;
        [SerializeField] private InventoryEvents _events;

        public bool DealDamage(int damage, Vector3 hitPoint = default)
        {
            _HP -= damage;
            _events.InvokeItemAdd(_dataToDropPerHit, _amountToDropPerHit);
            return _HP <= 0;
        }

        public void OnBreak()
        {
            Destroy(gameObject);
        }

        public string GetMessage()
        {
            return $"Tree\nJust a Tree\n{_HP} HP";
        }
    }

    public interface IBreakable : IMessageable
    {
        BreakTool BreakTool { get; }
        AudioClip HitSound { get; }
        GameObject HitParticlePrefab { get; }
        bool DealDamage(int damage, Vector3 hitPoint = default);
        void OnBreak();
    }

    public enum BreakTool
    {
        Rock
    }
}
