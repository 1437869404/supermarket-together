using System;
using UnityEngine.Serialization;

namespace __Project__.Scripts.WallPaintSystem
{
	[Serializable]
	public class BucketData
	{
		public int ProductID;

		[FormerlySerializedAs("colorType")]
		public int colorIndex;

		public int paintAmount;

		public BucketData(int id, int index, int paintCount)
		{
		}

		public BucketData()
		{
		}
	}
}
