using EntangledShift.Runtime.Item;
using System.Collections.Generic;

namespace EntangledShift.Runtime.Extensions
{
	public static class DictionaryExtensions
	{
		public enum EndOperation
		{
			Add,
			Update,
			Subtract,
			Remove
		}

		public static EndOperation AddOrUpdate(Dictionary<ItemData, int> dictionary, ItemData key, int value)
		{
			if (dictionary.ContainsKey(key))
			{
				dictionary[key] += value;
				return EndOperation.Update;
			}
			else
			{
				dictionary.Add(key, value);
				return EndOperation.Add;
			}
		}

		public static EndOperation SubractOrRemove(Dictionary<ItemData, int> dictionary, ItemData key, int value)
		{
			if (dictionary.ContainsKey(key))
			{
				dictionary[key] -= value;
				return EndOperation.Subtract;
			}
			else
			{
				dictionary.Remove(key);
				return EndOperation.Remove;
			}
		}
	}
}
