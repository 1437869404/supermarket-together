using UnityEngine;

namespace XFrameEffect
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	[AddComponentMenu(null)]
	public class PostFrameCompositor : MonoBehaviour
	{
		[HideInInspector]
		public XFrameManager xFrameManager;

		private Material bMatDefault;

		private Material bMatSharp;

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private void OnDisable()
		{
		}

		private void OnPostRender()
		{
		}
	}
}
