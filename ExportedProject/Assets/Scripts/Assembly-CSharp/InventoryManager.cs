using System;
using System.Collections.Generic;
using MyBox;
using UnityEngine;
using __Project__.Scripts.WallPaintSystem;

public class InventoryManager : Singleton<InventoryManager>
{
	private List<BoxData> m_Boxes;

	private List<FurnitureBoxData> m_ShelfBoxes;

	private List<FurnitureBoxData> m_BucketBoxes;

	[SerializeField]
	private Dictionary<int, int> m_DisplayedProducts;

	public Dictionary<int, Transform> occupiedList;

	public Action OnInventoryChanged;

	public Action<bool> OnPurchaseCompleted;

	public int testId;

	public List<int> DisplayedProducts => null;

	public Dictionary<int, int> Products => null;

	public int ProductCount(int ProductId)
	{
		return 0;
	}

	public int GetInventoryAmount(int productID)
	{
		return 0;
	}

	private void Start()
	{
	}

	private void LoadBoxDatas()
	{
	}

	private void LoadDisplayedProductData()
	{
	}

	public void AddBox(BoxData boxData)
	{
	}

	public void AddBox(FurnitureBoxData boxData)
	{
	}

	public void AddBox(BucketData data, FurnitureBoxData boxData)
	{
	}

	public void RemoveBox(BoxData boxData)
	{
	}

	public void RemoveBox(FurnitureBoxData boxData)
	{
	}

	public void RemoveBox(FurnitureBoxData boxData, BucketData data)
	{
	}

	public void AddProductToDisplay(ItemQuantity productData)
	{
	}

	public void RemoveProductFromDisplay(ItemQuantity productData)
	{
	}

	public bool IsProductDisplayed(int productID)
	{
		return false;
	}

	public void OccupyProduct(int id, Transform sender)
	{
	}

	private bool GetOccupiedProduct(Transform sender, out int occupiedId)
	{
		occupiedId = default;
		return false;
	}

	public void UnOccupyProduct(int id)
	{
	}

	public bool IsOccupiedByAnother(int id, Transform sender)
	{
		return false;
	}
}
