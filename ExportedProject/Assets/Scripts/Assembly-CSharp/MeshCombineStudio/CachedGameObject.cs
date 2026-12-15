using System;
using UnityEngine;

namespace MeshCombineStudio
{
	[Serializable]
	public class CachedGameObject
	{
		public GameObject go;

		public Transform t;

		public MeshRenderer mr;

		public MeshFilter mf;

		public Mesh mesh;

		public Matrix4x4 mt;

		public Matrix4x4 mtNormals;

		public CachedGameObject(GameObject go, Transform t, MeshRenderer mr, MeshFilter mf, Mesh mesh)
		{
		}

		public CachedGameObject(CachedComponents cachedComponent)
		{
		}
	}
}
