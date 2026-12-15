using System;

[Serializable]
public class Pricing
{
	public int ProductID;

	public float Price;

	public int LastChangeDate;

	public float AvgCost => 0f;

	public float PreviousCost => 0f;

	public float MarketPrice => 0f;

	public float Profit => 0f;

	public float SellingPrice => 0f;

	public Pricing(Pricing pricing)
	{
	}

	public Pricing(int id, float price)
	{
	}

	public Pricing(int id, float price, float previousPrice, int lastChangeDate)
	{
	}
}
