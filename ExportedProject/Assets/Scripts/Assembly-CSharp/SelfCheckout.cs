using UnityEngine;

public class SelfCheckout : MonoBehaviour
{
	[SerializeField]
	private Checkout m_Checkout;

	[SerializeField]
	private GameObject m_ShoppingBag;

	[SerializeField]
	private bool m_IsMirrrored;

	[SerializeField]
	public GameObject m_RepairIndicator;

	[SerializeField]
	public Transform CustomerHelperStandPosition;

	[SerializeField]
	public Transform CustomerHelperHelpPosition;

	[Header("Settings")]
	[SerializeField]
	private float m_CustomerScanningInterval;

	[SerializeField]
	private float m_PlayerScanningInterval;

	[SerializeField]
	private float m_CashierScanningInterval;

	[SerializeField]
	private float m_CashierBoostedScanningInterval;

	[Header("SFX")]
	[SerializeField]
	private SFXInstance m_CashierSFX;

	private CustomerHelper m_CustomerHelper;

	[SerializeField]
	private Renderer m_Renderer;

	[SerializeField]
	private Texture2D updateTexture;

	public GameObject ShoppingBag => null;

	public float PlayerScanningInterval => 0f;

	public CustomerHelper CustomerHelper
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	public void CheckUpdate(bool isUpdate)
	{
	}

	public float SetRepairIntervals()
	{
		return 0f;
	}

	public void RepairSelfCheckout()
	{
	}

	public void StartSelfCheckout()
	{
	}

	public void StartCustomerHelperCheckout()
	{
	}

	private void ForceFinish()
	{
	}

	public void FinishSelfCheckout()
	{
	}

	public void SetScale()
	{
	}

	private void UnsubscribeDayCycle()
	{
	}

	private void OnDayFinished()
	{
	}

	public void ResetCheckout()
	{
	}

	public void Setup(CustomerHelper customerHelper)
	{
	}

	public void RemoveCustomerHelper()
	{
	}

	public void UpdateCustomerHelpersPosition()
	{
	}
}
