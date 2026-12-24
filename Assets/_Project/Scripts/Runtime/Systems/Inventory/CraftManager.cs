using EntangledShift.Runtime.Bootstrap;
using EntangledShift.Runtime.Item;
using EntangledShift.Runtime.UI;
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
		[SerializeField] private TMP_Text _descriptionText;
		[SerializeField] private AudioClip _clipSuccess;
		[SerializeField] private AudioClip _clipFailure;
		[SerializeField] private TMP_Text _invalidOperationMessage;
		[SerializeField] private InvalidOperationMessageService _messageService;

		[Header("Invalid  Operation Messages")]
		[SerializeField] private string _notEnoughSpaceText = "Not enough inventory space";
		[SerializeField] private string _notEnoughResourcesText = "Not enough resources";
		[SerializeField] private string _recipeIsNotChoosenText = "Choose the recipe first";

		// recipe variables
		private RecipeItemData _selectedRecipe;
		private TMP_Text _amountText;
		private GameObject _slot;
		private Image _slotImage;

		// start Values
		private Sprite _startIcon;
		private string _startTitle;
		private string _startDescription;

		private bool _update = false;

		void Awake()
		{
			foreach (var recipe in _recipesDataBase.Recipes)
			{
				GameObject slot = Instantiate(_recipePrefab, _recipesContent.transform);
				slot.GetComponent<CraftRecipeUI>().Initialize(recipe, this);
			}
			_startIcon = _sectionIcon.sprite;
			_startTitle = _sectionTitle.text;
			_startDescription = _descriptionText.text;
		}

		private void OnEnable()
		{
			Clear();
			ShowEmpty();
			_update = false;
		}

		public void ShowRecipe(CraftRecipeUI recipe)
		{
			foreach (Transform child in _resourcesContent.transform)
			{
				Destroy(child.gameObject);
			}

			_selectedRecipe = recipe.Recipe;
			_update = true;
			foreach (var resource in _selectedRecipe.Ingredients)
			{
				_slot = Instantiate(_resourcePrefab, _resourcesContent.transform);
				_slotImage = _slot.GetComponentInChildren<Image>();
				_slotImage.sprite = resource.Item.Icon;
				_amountText = _slot.GetComponentInChildren<TMP_Text>();
				_amountText.text = $"{_inventorySystem.GetItemAmount(resource.Item)}/{resource.Amount}";
				_amountText.color = _inventorySystem.GetItemAmount(resource.Item) >= resource.Amount ? Color.green : Color.red;
			}
			_sectionIcon.sprite = recipe.Recipe.ResultItem.Item.Icon;
			_sectionTitle.text = recipe.Recipe.ResultItem.Item.ShowName;
			_descriptionText.text = recipe.Recipe.ResultItem.Item.Description;
		}

		public void CraftSelectedRecipe()
		{
			if (_selectedRecipe == null)
			{
				_messageService.Animate(_invalidOperationMessage, _recipeIsNotChoosenText);
				return;
			}

			if (_inventorySystem.IsEnoughtItem(_selectedRecipe))
			{
				foreach (var resource in _selectedRecipe.Ingredients)
				{
					_inventorySystem.RemoveItem(resource.Item, resource.Amount);
				}

				// yeah, I know. very "efficient" and "clean" approach.
				// I just wasn't in the mood to make method like "_inventorySystem.Model.TryAddItem(params)"
				var operation = _inventorySystem.Model.AddItem(_selectedRecipe.ResultItem.Item, _selectedRecipe.ResultItem.Amount);

				if (operation == Inventory.EndOperation.Success)
				{
					if (AudioController.Instance) AudioController.Instance.PlayOneShotUISound(_clipSuccess);
				}
				else
				{
					if (AudioController.Instance && _clipFailure) AudioController.Instance.PlayOneShotUISound(_clipFailure);
					_messageService.Animate(_invalidOperationMessage, _notEnoughSpaceText);

					foreach (var resource in _selectedRecipe.Ingredients)
					{
						_inventorySystem.AddItem(resource.Item, resource.Amount);
					}
					_inventorySystem.RemoveItem(_selectedRecipe.ResultItem.Item, _selectedRecipe.ResultItem.Amount);
				}
			}
			else
			{
				_messageService.Animate(_invalidOperationMessage, _notEnoughResourcesText);
			}

			foreach (var resource in _selectedRecipe.Ingredients)
			{
				_amountText = _slot.GetComponentInChildren<TMP_Text>();
				_amountText.text = $"{_inventorySystem.GetItemAmount(resource.Item)}/{resource.Amount}";
				_amountText.color = _inventorySystem.GetItemAmount(resource.Item) >= resource.Amount ? Color.green : Color.red;
			}
		}

		private void ShowEmpty()
		{
			_sectionIcon.sprite = _startIcon;
			_sectionTitle.text = _startTitle;
			_descriptionText.text = _startDescription;
			foreach (Transform child in _resourcesContent.transform)
			{
				Destroy(child.gameObject);
			}
		}
		private void Clear()
		{
			_selectedRecipe = null;
			_amountText = null;
			_slot = null;
			_slotImage = null;
			_update = false;
		}
		private void Update()
		{
			if (_update)
			{
				foreach (var resource in _selectedRecipe.Ingredients)
				{
					_amountText = _slot.GetComponentInChildren<TMP_Text>();
					_amountText.text = $"{_inventorySystem.GetItemAmount(resource.Item)}/{resource.Amount}";
					_amountText.color = _inventorySystem.GetItemAmount(resource.Item) >= resource.Amount ? Color.green : Color.red;
				}
			}
		}
	}
}
