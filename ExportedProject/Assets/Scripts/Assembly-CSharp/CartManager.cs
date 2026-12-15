using MyBox;
using UnityEngine;

public class CartManager : Singleton<CartManager>
{
	public MarketShoppingCart MarketShoppingCart;

	[SerializeField]
	private CartData m_CartData;

	public CartData CartData
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	public void Initialize()
	{
	}

	public void AddCart(ItemQuantity salesItem, SalesType salesType)
	{
	}

	public void ReduceCart(ItemQuantity salesItem, SalesType salesType)
	{
	}
}
