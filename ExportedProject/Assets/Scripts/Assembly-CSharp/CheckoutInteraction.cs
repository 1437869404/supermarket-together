using System;
using UnityEngine;

public class CheckoutInteraction : Interaction
{
	public static CheckoutInteraction Instance;

	[SerializeField]
	private float m_MaxRaycastDistance_ForScanning;

	[SerializeField]
	private LayerMask m_ProductLayer;

	[SerializeField]
	private LayerMask m_MoneyLayer;

	[SerializeField]
	private LayerMask m_PosTerminalLayer;

	[SerializeField]
	private float m_ScanningInterval;

	private Checkout m_Checkout;

	private Checkout.State m_State;

	private Product m_CurrentProduct;

	private MoneyPack m_CurrentMoney;

	private PosTerminal m_CurrentPosTerminal;

	private Camera m_MainCamera;

	private RaycastHit m_Hit;

	private Ray m_Ray;

	private bool m_PlacingMode;

	private float m_lastScanTime;

	private bool m_isGamepad;

	private bool m_isGamepadTriggered;

	public Action<Checkout> onCheckoutBoxed;

	public Action<Checkout> onCheckoutClosed;

	public override IInteractable Interactable
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override bool Enable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool PlacingMode
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private bool CollectingChange => false;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	public void CheckoutStateChanged()
	{
	}

	private void OnUse(bool down)
	{
	}

	private void OnOpenClose()
	{
	}

	private void OnTake(bool down)
	{
	}

	private void OnGamepadTriggered(bool down)
	{
	}

	private void OnApproveCheckout()
	{
	}

	private void OnBack()
	{
	}

	private void OnRotate(bool clockvise)
	{
	}

	private void OnClose()
	{
	}

	private void StartScanning()
	{
	}

	private void StartRaycastingMoney()
	{
	}

	private void StartRaycastingPosTerminal()
	{
	}

	private void InteractWithProduct()
	{
	}

	private void InteractWithMoney(bool add)
	{
	}

	private void InteractWithPosTerminal()
	{
	}

	private void InteractWithCustomerPayment()
	{
	}

	private void PlaceCheckout()
	{
	}

	public void DefaultHint(bool show)
	{
	}

	public void ScanningHint(bool show)
	{
	}

	public void PosTerminalHint(bool show)
	{
	}

	public void TakingPaymentHint(bool show)
	{
	}

	public void ChangeHints(bool show)
	{
	}

	public void ApproveHint(bool show)
	{
	}

	public void OpenCloseHint(bool show)
	{
	}

	public void MovingHints(bool show)
	{
	}
}
