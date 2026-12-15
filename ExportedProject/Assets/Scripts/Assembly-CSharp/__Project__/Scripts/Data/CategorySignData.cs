using System;
using UnityEngine;

namespace __Project__.Scripts.Data
{
	[Serializable]
	public class CategorySignData
	{
		public string SignName;

		public int SignNameColorIndex;

		public int NameBackGroundColorIndex;

		public int AtlasIndex;

		public Vector2Int AtlasPosition;

		public int IconIndex;

		public int FurnitureID;

		public TransformData Transform;

		public void Clear()
		{
		}
	}
}
