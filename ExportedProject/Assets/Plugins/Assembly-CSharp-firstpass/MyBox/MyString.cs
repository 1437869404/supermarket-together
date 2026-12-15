using System.Collections.Generic;
using UnityEngine;

namespace MyBox
{
	public static class MyString
	{
		public static bool IsNullOrEmpty(this string str)
		{
			return false;
		}

		public static bool NotNullOrEmpty(this string str)
		{
			return false;
		}

		public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
		{
			return null;
		}

		public static T GetOrAddComponent<T>(this Component component) where T : Component
		{
			return null;
		}

		public static T GetRandom<T>(this T[] collection)
		{
			return default;
		}

		public static T GetRandom<T>(this IList<T> collection)
		{
			return default;
		}

		public static T GetRandom<T>(this IEnumerable<T> collection)
		{
			return default;
		}
	}
}
