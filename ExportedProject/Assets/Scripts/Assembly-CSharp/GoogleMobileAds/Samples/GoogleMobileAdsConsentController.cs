using System;
using UnityEngine;
using UnityEngine.UI;

namespace GoogleMobileAds.Samples
{
	public class GoogleMobileAdsConsentController : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("Button to show user consent and privacy settings.")]
		private Button _privacyButton;

		[SerializeField]
		[Tooltip("GameObject with the error popup.")]
		private GameObject _errorPopup;

		[SerializeField]
		[Tooltip("Error message for the error popup,")]
		private Text _errorText;

		public bool CanRequestAds => false;

		private void Start()
		{
		}

		public void GatherConsent(Action<string> onComplete)
		{
		}

		public void ShowPrivacyOptionsForm(Action<string> onComplete)
		{
		}

		public void ResetConsentInformation()
		{
		}

		private void UpdatePrivacyButton()
		{
		}

		private void UpdateErrorPopup(string message)
		{
		}
	}
}
