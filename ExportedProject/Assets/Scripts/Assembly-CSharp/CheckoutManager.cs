using System;
using System.Collections.Generic;
using MyBox;
using UnityEngine;

public class CheckoutManager : Singleton<CheckoutManager>
{
	private List<Checkout> m_Checkouts;

	private List<Checkout> m_SelfCheckouts;

	private List<Checkout> m_CheckoutsWithCashier;

	private List<Checkout> m_CheckoutsWithCustomerHelper;

	private List<Checkout> m_SelfCheckoutsNeedHelp;

	private List<CheckoutData> m_CheckoutDatas;

	private List<Checkout> m_TempCheckouts;

	private List<Cashier> m_Cashiers;

	private float m_LastCustomerHelpDate;

	private float m_currCustomerDate;

	[SerializeField]
	private Transform m_DefaultCheckoutPosition;

	[SerializeField]
	private float m_MinCustomerHelpTime;

	[SerializeField]
	private float m_MaxCustomerHelpTime;

	[SerializeField]
	private int m_MinCustomerHelpCount;

	public int completedCustomerCount;

	public Action onCheckoutCompleted;

	public List<CheckoutData> Data
	{
		set
		{
		}
	}

	public List<Cashier> Cashiers => null;

	public List<Checkout> CheckoutsWithCashier
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public List<Checkout> CheckoutsWithCustomerHelper
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public List<Checkout> SelfCheckoutsNeedHelp => null;

	public int SelfCheckoutCount => 0;

	public Checkout GetAvailableCheckout => null;

	private void Update()
	{
	}

	public bool HasAvailableCashierSlot(int totalCashierCount)
	{
		return false;
	}

	public Checkout GetAvailableCheckoutForEmployee()
	{
		return null;
	}

	public Checkout GetAvailableSelfCheckoutForEmployee()
	{
		return null;
	}

	private void Start()
	{
	}

	public List<Customer> GetAwaitingCustomer(int amount)
	{
		return null;
	}

	public void AddCheckout(Checkout checkout)
	{
	}

	public void RemoveCheckout(Checkout checkout)
	{
	}

	public void AddOrMoveCashier(Cashier loadcashier = null)
	{
	}

	public void AddOrMoveCustomerHelper(CustomerHelper loadcustomerhelper = null)
	{
	}

	public CustomerHelper GetCustomerHelperToHelp(Checkout requester)
	{
		return null;
	}

	public bool CustomerNeedHelp()
	{
		return false;
	}

	public void RemoveCashier(Cashier cashier)
	{
	}

	private void SetupCheckouts()
	{
	}

	private void LoadCheckoutData()
	{
	}
}
