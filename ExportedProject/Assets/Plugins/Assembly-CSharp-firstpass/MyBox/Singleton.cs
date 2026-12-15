using UnityEngine;

namespace MyBox
{
	/// <summary>
	/// 单例基类。原版导出为 `Instance => null` 的空桩，
	/// 这里补上真实实现，否则所有继承它的管理器在运行时都是 null。
	/// </summary>
	public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
	{
		private static T _instance;

		private static bool _quitting;

		public static T Instance
		{
			get
			{
				if (_quitting) return null;

				if (_instance == null)
				{
					_instance = FindObjectOfType<T>();
					if (_instance == null)
					{
						Debug.LogWarning($"[Singleton] {typeof(T).Name} 在场景中不存在，已自动创建");
						var go = new GameObject(typeof(T).Name);
						_instance = go.AddComponent<T>();
					}
				}
				return _instance;
			}
		}

		public static bool HasInstance => !_quitting && _instance;

		protected virtual void Awake()
		{
			InitializeSingleton(true);
		}

		protected virtual void OnDestroy()
		{
			if (ReferenceEquals(_instance, this))
				_instance = null;
		}

		private void OnApplicationQuit()
		{
			_quitting = true;
		}

		/// <summary>把自己登记为单例；重复实例会被销毁</summary>
		protected void InitializeSingleton(bool persistent = true)
		{
			var self = this as T;
			if (self == null) return;

			if (_instance != null && !ReferenceEquals(_instance, self))
			{
				// 场景里已有一份，销毁多余的
				Destroy(gameObject);
				return;
			}

			_instance = self;
			_quitting = false;

			if (persistent && transform.parent == null)
				DontDestroyOnLoad(gameObject);
		}

		/// <summary>允许测试或场景重载时手动重置</summary>
		public static void ResetInstance()
		{
			_instance = null;
			_quitting = false;
		}
	}
}