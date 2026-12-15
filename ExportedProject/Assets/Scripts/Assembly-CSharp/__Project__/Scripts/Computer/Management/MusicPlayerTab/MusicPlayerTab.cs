using UnityEngine;
using UnityEngine.UI;

namespace __Project__.Scripts.Computer.Management.MusicPlayerTab
{
	public class MusicPlayerTab : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_LockedUI;

		[SerializeField]
		private GameObject m_UnlockedUI;

		[SerializeField]
		private Button m_PurchaseBtn;

		[SerializeField]
		private GameObject m_PurchasesUI;

		public bool IsSpeakerExist()
		{
			return false;
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void UpdateUI()
		{
		}

		private void UpdatePurchaseMusic(bool isPurchase)
		{
		}
	}
}
