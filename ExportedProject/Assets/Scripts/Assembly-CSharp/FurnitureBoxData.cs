using System;
using UnityEngine;
using __Project__.Scripts.Data;
using __Project__.Scripts.WallPaintSystem;

[Serializable]
public class FurnitureBoxData
{
	public BoxSize Size;

	public TransformData Transform;

	public int FurnitureID;

	public BucketData bucketData;

	public CategorySignData categorySignData;

	[HideInInspector]
	public DisplayData displayData;

	public FurnitureSO Furniture => null;

	public BucketSo Bucket => null;
}
