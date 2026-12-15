using System.Collections.Generic;
using UnityEngine;

namespace TinyGiantStudio.Modules
{
	public class ModuleApplier : MonoBehaviour
	{
		public GameObject moduleTarget;

		[Tooltip("Target needs to be enabled to apply module")]
		public List<ModuleContainer> modules;

		public bool applyModules;

		[ContextMenu("Apply all modules")]
		public void ApplyAllModule()
		{
		}

		public void ApplyModule(int i)
		{
		}
	}
}
