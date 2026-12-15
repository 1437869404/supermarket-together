using System.Collections.Generic;
using UnityEngine;

namespace GoogleMobileAds.Samples
{
	[AddComponentMenu("GoogleMobileAds/Samples/GoogleMobileAdsController")]
	public class GoogleMobileAdsController : MonoBehaviour
	{
		internal static List<string> TestDeviceIds;

		private static bool? _isInitialized;

		[SerializeField]
		[Tooltip("Controller for the Google User Messaging Platform (UMP) Unity plugin.")]
		private GoogleMobileAdsConsentController _consentController;

		private void Start()
		{
		}

		private void InitializeGoogleMobileAdsConsent()
		{
		}

		private void InitializeGoogleMobileAds()
		{
		}

		public void OpenAdInspector()
		{
		}

		public void OpenPrivacyOptions()
		{
		}
	}
}
