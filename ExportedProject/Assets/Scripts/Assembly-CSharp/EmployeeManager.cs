using System;
using System.Collections.Generic;
using MyBox;
using UnityEngine;

public class EmployeeManager : Singleton<EmployeeManager>
{
	[SerializeField]
	private Transform[] m_RestockerSpawnPositions;

	private List<int> m_CashiersData;

	private List<int> m_RestockersData;

	private List<int> m_CustomerHelpersData;

	private List<Cashier> m_ActiveCashiers;

	private List<Restocker> m_ActiveRestockers;

	private List<CustomerHelper> m_ActiveCustomerHelpers;

	private HashSet<int> m_OccupiedProductsByRestockers;

	public Action OnEmployeeManagerLoadDone;

	public Action<Restocker> onRestockerFired;

	public List<int> CashiersData => null;

	public List<Cashier> ActiveCashiers => null;

	public List<CustomerHelper> ActiveCustomerHelpers => null;

	public List<CustomerHelper> FreeCustomerHelpers => null;

	public PlayerPaymentData DailyWage => null;

	private void Start()
	{
	}

	public void HireCashier(int cashierID, float hiringCost)
	{
	}

	public void FireCashier(int cashierID)
	{
	}

	public bool IsCashierHired(int cashierID)
	{
		return false;
	}

	public Cashier GetAvailableCashier()
	{
		return null;
	}

	public CustomerHelper GetAvailableCustomerHelper()
	{
		return null;
	}

	public void PoolCashier(Cashier cashier)
	{
	}

	public void HireRestocker(int restockerID, float hiringCost)
	{
	}

	public void FireRestocker(int restockerID)
	{
	}

	public bool IsRestockerHired(int restockerID)
	{
		return false;
	}

	public Restocker GetRestockerByID(int restockerID)
	{
		return null;
	}

	public Transform GetSpawnPosition(int restockerID)
	{
		return null;
	}

	public bool IsProductOccupied(int productID)
	{
		return false;
	}

	public void HireCustomerHelper(int customerHelperID, float hiringCost)
	{
	}

	public void FireCustomerHelper(int customerHelperID)
	{
	}

	public bool IsCustomerHelperHired(int customerHelperID)
	{
		return false;
	}

	private void LoadData()
	{
	}

	private void SpawnCashier(int cashierID)
	{
	}

	public void DespawnCashier(int cashierID, bool isFired = false)
	{
	}

	private void SpawnRestocker(int restockerID)
	{
	}

	private void DespawnRestocker(int restockerID)
	{
	}

	private void SpawnCustomerHelper(int customerHelperID)
	{
	}

	public void DespawnCustomerHelper(int customerHelperID, bool isFired = false)
	{
	}
}
