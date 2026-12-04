using EntangledShift.Runtime.Item;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EntangledShift.Runtime.Inventory
{
    public class CraftRecipeUI : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _amountText;

        public RecipeItemData Recipe { get; private set; }
        private CraftManager _craftManager;

        public void Initialize(RecipeItemData recipe, CraftManager craftManager)
        {
            Recipe = recipe;
            _craftManager = craftManager;
            _icon.sprite = recipe.ResultItem.Item.Icon;
            _amountText.text = recipe.ResultItem.Amount.ToString();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            // Handle click event, e.g., show recipe details or initiate crafting
            _craftManager.ShowRecipe(this);
        }
    }
}
