using EntangledShift.Runtime.Item;
using UnityEngine;

namespace EntangledShift.Runtime.Inventory
{
    [CreateAssetMenu(fileName = "RecipesDataBase", menuName = "Scriptable Objects/RecipesDataBase")]
    public class RecipesDataBase : ScriptableObject
    {
        [field: SerializeField] public RecipeItemData[] Recipes { get; private set; }
    }
}
