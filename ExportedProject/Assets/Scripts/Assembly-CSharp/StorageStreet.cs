using System;
using System.Collections.Generic;
using MyBox;

public class StorageStreet : Singleton<StorageStreet>
{
	public List<Box> boxes;

	public Action<Box> OnTakeBoxFromStreet;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnStartedNewDay()
	{
	}

	public void SubscribeBox(Box box)
	{
	}

	public List<Box> GetBoxesFromStreet()
	{
		return null;
	}

	public List<Box> GetAllBoxesFromStreet()
	{
		return null;
	}

	public Box GetBoxFromStreet(int productID)
	{
		return null;
	}
}
