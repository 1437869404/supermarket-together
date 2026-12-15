using UnityEngine;
using UnityEngine.UI;

public class CartItem : SalesUIElement
{
	private MarketShoppingCart m_ShoppingCart;

	[SerializeField]
	private Image m_ItemVisual;

	public ItemQuantity SalesItem => null;

	public void Setup(ItemQuantity salesItemData, MarketShoppingCart shoppingCart, SalesType salesType)
	{
	}

	public void Setup(ItemQuantity salesItemData, MarketShoppingCart shoppingCart, SalesType salesType, Sprite itemTexture)
	{
	}

	public void Setup(ItemQuantity salesItemData, MarketShoppingCart shoppingCart, SalesType salesType, Color itemColor)
	{
	}

	public new void OnItemCountChangedByButtons(int amount)
	{
	}

	public override void OnItemCountChangedByInput(string input)
	{
	}

	public void RemoveProductFromCart()
	{
	}

	public void UpdateUnitPrice()
	{
	}
}
