using EntangledShift.Runtime.Item;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EntangledShift.Runtime.Inventory
{
    public class CraftManager : MonoBehaviour
    {
        [SerializeField] private RecipesDataBase _recipesDataBase;
        [SerializeField] private GameObject _recipesContent;
        [SerializeField] private GameObject _resourcesContent;
        [SerializeField] private GameObject _recipePrefab;
        [SerializeField] private GameObject _resourcePrefab;
        [SerializeField] private Image _sectionIcon;
        [SerializeField] private TMP_Text _sectionTitle;
        [SerializeField] private InventorySystem _inventorySystem;

        private RecipeItemData _selectedRecipe;

        void Awake()
        {
            foreach (var recipe in _recipesDataBase.Recipes)
            {
                GameObject slot = Instantiate(_recipePrefab, _recipesContent.transform);
                slot.GetComponent<CraftRecipeUI>().Initialize(recipe, this);
            }
        }

        public void ShowRecipe(CraftRecipeUI recipe)
        {
            foreach (Transform child in _resourcesContent.transform)
            {
                Destroy(child.gameObject);
            }

            _selectedRecipe = recipe.Recipe;
            foreach (var resource in recipe.Recipe.Ingredients)
            {
                GameObject slot = Instantiate(_resourcePrefab, _resourcesContent.transform);
                slot.GetComponentInChildren<Image>().sprite = resource.Item.Icon;
                slot.GetComponentInChildren<TMP_Text>().text = resource.Amount.ToString();
            }
            _sectionIcon.sprite = recipe.Recipe.ResultItem.Item.Icon;
            _sectionTitle.text = recipe.Recipe.ResultItem.Item.ShowName;
        }

        public void CraftSelectedRecipe()
        {
            if (_selectedRecipe == null) return;
            if (_inventorySystem.IsEnoughResources(_selectedRecipe))
            {
                foreach (var resource in _selectedRecipe.Ingredients)
                {
                    _inventorySystem.RemoveItem(resource.Item, resource.Amount);
                }
                _inventorySystem.AddItem(_selectedRecipe.ResultItem.Item, _selectedRecipe.ResultItem.Amount);
            }
            else
            {
                Debug.Log("Not enough resources to craft " + _selectedRecipe.ResultItem.Item.ShowName);
            }
        }
    }
}
