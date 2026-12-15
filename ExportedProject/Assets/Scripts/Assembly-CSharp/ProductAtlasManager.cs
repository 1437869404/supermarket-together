using System.Collections.Generic;
using MyBox;
using UnityEngine;
using UnityEngine.UI;

public class ProductAtlasManager : Singleton<ProductAtlasManager>
{
	[SerializeField]
	private List<Material> atlasedMaterials;

	public void GetProductIcon(int productID, RawImage image)
	{
	}

	public void SetLabelData(int productID, MeshRenderer mRend)
	{
	}

	public void SetFurnitureIcon(int furnitureID, MeshRenderer mRend)
	{
	}

	public void SetBucketIcon(int furnitureID, MeshRenderer mRend)
	{
	}

	public void SetFloorIcon(int furnitureID, MeshRenderer mRend)
	{
	}

	public void SetCategorySignIcon(Vector2Int iconIndex, MeshRenderer mRend)
	{
	}
}
