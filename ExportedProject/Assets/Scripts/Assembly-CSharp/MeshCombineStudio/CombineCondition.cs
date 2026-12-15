using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MeshCombineStudio
{
	[Serializable]
	public struct CombineCondition
	{
		public static HashSet<object> countSet;

		public int matInstanceId;

		public int lightmapIndex;

		public ShadowCastingMode shadowCastingMode;

		public bool receiveShadows;

		public LightProbeUsage lightProbeUsage;

		public ReflectionProbeUsage reflectionProbeUsage;

		public Transform probeAnchor;

		public MotionVectorGenerationMode motionVectorGenerationMode;

		public int layer;

		public static CombineCondition Default => default;

		public static void MakeFoundReport(FoundCombineConditions fcc)
		{
		}

		public void ReadFromGameObject(CombineConditionSettings combineConditions, bool copyBakedLighting, GameObject go, MeshRenderer mr, Material mat)
		{
		}

		public void WriteToGameObject(GameObject go, MeshRenderer mr)
		{
		}
	}
}
