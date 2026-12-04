using System;
using UnityEngine;

namespace EntangledShift.Runtime.Item
{
    [CreateAssetMenu(fileName = "RecipeItemData", menuName = "Scriptable Objects/RecipeItemData")]
    public class RecipeItemData : ScriptableObject
    {
        [field: SerializeField] public RecipeResult ResultItem { get; private set; }
        [field: SerializeField] public RecipeIngredient[] Ingredients { get; private set; }
    }
    [Serializable]
    public struct RecipeIngredient
    {
        public ItemData Item;
        public int Amount;
    }
    [Serializable]
    public struct RecipeResult
    {
        public ItemData Item;
        public int Amount;
    }
}
