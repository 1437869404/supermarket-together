using System;
using System.Collections.Generic;
using __Project__.Scripts.WallPaintSystem;

[Serializable]
public class RackSlotData
{
	public List<BoxData> RackedBoxDatas;

	public List<BucketData> RackedBuckedDatas;

	public int ProductID;

	public int BoxID;

	public int TotalProductCount => 0;

	public int BoxCount => 0;

	public void Clear()
	{
	}

	public void Setup(int productID, int boxID)
	{
	}
}
