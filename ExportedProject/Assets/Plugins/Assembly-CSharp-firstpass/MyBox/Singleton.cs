using UnityEngine;

namespace MyBox
{
	public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
	{
		private static T _instance;

		public static T Instance => null;

		protected void InitializeSingleton(bool persistent = true)
		{
		}
	}
}
