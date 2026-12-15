using System;
using System.Collections.Generic;
using MyBox;
using UnityEngine;

public class DeliveryManager : Singleton<DeliveryManager>
{
	public Action<List<GameObject>> OnDeliveryCompleted;

	[Header("Test Settings")]
	public float space;

	[Header("Copmponents")]
	[SerializeField]
	private Transform m_DeliveryPosition;

	public void Delivery(CartData cartData)
	{
	}
}
