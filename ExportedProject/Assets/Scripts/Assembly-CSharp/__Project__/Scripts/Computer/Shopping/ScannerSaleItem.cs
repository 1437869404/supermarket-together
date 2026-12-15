using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace __Project__.Scripts.Computer.Shopping
{
	public class ScannerSaleItem : ToolSalesItem
	{
		[SerializeField]
		private float m_Price;

		[SerializeField]
		private int m_RequiredLicenceCount;

		[SerializeField]
		private TMP_Text m_PriceText;

		[SerializeField]
		private Image m_AlreadyPurchasedImage;

		[SerializeField]
		private Button m_PurchaseButton;

		[SerializeField]
		private TMP_Text m_RequiredLicenceCountText;

		[SerializeField]
		private TMP_Text m_RequiredLicenceText;

		[SerializeField]
		private Color m_False;

		[SerializeField]
		private Color m_True;

		private bool m_IsWarningShowed;

		private bool IsPurchased => false;

		private bool IsUnlocked => false;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnComputerInteractionStopped()
		{
		}

		public void Setup()
		{
		}

		private void LockScanner()
		{
		}

		private void UnlockScanner()
		{
		}

		private void AlreadyPurchased()
		{
		}

		public void Purchase()
		{
		}

		private void UpdateButtonInteraction(float _, MoneyManager.TransitionType type)
		{
		}
	}
}
