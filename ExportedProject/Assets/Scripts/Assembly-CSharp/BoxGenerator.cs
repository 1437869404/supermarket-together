using MyBox;
using UnityEngine;
using __Project__.Scripts.FloorPaintSystem;
using __Project__.Scripts.WallPaintSystem;

public class BoxGenerator : Singleton<BoxGenerator>
{
	[SerializeField]
	private FurnitureBox[] m_ShelfBoxPrefabs;

	[SerializeField]
	private FloorBox m_FloorBoxPrefab;

	public Box SpawnBox(ProductSO product, Vector3 position, Quaternion rotation)
	{
		return null;
	}

	public FurnitureBox SpawnBox(FurnitureSO shelf, Vector3 position, Quaternion rotation)
	{
		return null;
	}

	public Box SpawnBox(ProductSO product, Vector3 position, Quaternion rotation, Transform parent)
	{
		return null;
	}

	public FurnitureBox SpawnBox(FurnitureSO shelf, Vector3 position, Quaternion rotation, Transform parent)
	{
		return null;
	}

	public FurnitureBox SpawnBox(BucketData data, BucketSo bucket, Vector3 position, Quaternion rotation)
	{
		return null;
	}

	public Box SpawnBox(Vector3 position, Quaternion rotation, BoxData data)
	{
		return null;
	}

	public Box SpawnBox(Vector3 position, Quaternion rotation, BoxData data, Transform parent)
	{
		return null;
	}

	public FurnitureBox SpawnBox(Vector3 position, Quaternion rotation, FurnitureBoxData data)
	{
		return null;
	}

	public FloorBox SpawnBox(Vector3 position, Quaternion rotation, FloorBoxData data)
	{
		return null;
	}

	private Box GetBoxBySize(BoxSize boxSize)
	{
		return null;
	}

	private FurnitureBox GetShelfBoxBySize(BoxSize boxSize)
	{
		return null;
	}
}
