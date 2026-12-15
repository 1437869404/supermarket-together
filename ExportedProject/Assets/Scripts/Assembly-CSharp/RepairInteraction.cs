using System;
using MyBox;
using UnityEngine;

public class RepairInteraction : Singleton<RepairInteraction>
{
	[SerializeField]
	public float HoldingInteractionTime;

	private bool m_Holding;

	private float m_HoldingPercentage;

	private float m_HoldingTime;

	public Action<bool> onRepairStateChanged;

	public Action<float> onRepairing;

	public IInteractable LastInteractable;

	public float HoldingTime => 0f;

	public float HoldingPercentage
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool Holding
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void OnUse(bool isDown)
	{
	}

	private void SetRepairInteraction(bool value)
	{
	}

	private void CheckForHoldingInteraction()
	{
	}
}
