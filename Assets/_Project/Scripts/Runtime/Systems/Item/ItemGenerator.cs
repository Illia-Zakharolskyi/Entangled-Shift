using EntangledShift.Runtime.Inventory;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace EntangledShift.Runtime.Item
{
    public class ItemGenerator : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private List<ItemPass> _items;
        [SerializeField] private InventoryEvents _events;

        [Header("Settings")]
        [SerializeField] private float _rangeMin;
        [SerializeField] private float _rangeMax;

        [Serializable]
        struct ItemPass
        {
            public ItemData Data;
            public int Amount;
        }

        void Awake()
        {
            foreach (var item in _items)
            {
                int itemCount = item.Amount;
                while (itemCount > 0)
                {
                    itemCount--;
                    GameObject obj = Instantiate(item.Data.PrefabToDrop, new Vector3(ReturnRandom(transform.position.x), transform.position.y, transform.position.z), Quaternion.identity);
                    obj.AddComponent<WorldItem>().Init(item.Data, 1, _events);
                }
            }
        }

        private float ReturnRandom(float vector)
        {
            return vector + UnityEngine.Random.Range(_rangeMin, _rangeMax);
        }
    }
}
