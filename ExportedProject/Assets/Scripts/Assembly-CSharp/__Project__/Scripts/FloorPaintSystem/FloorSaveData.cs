using System;

namespace __Project__.Scripts.FloorPaintSystem
{
	[Serializable]
	public class FloorSaveData
	{
		public int floorId;

		public FloorTextureData textureData;

		public FloorSaveData()
		{
		}

		public FloorSaveData(int id, FloorTextureData data)
		{
		}
	}
}
