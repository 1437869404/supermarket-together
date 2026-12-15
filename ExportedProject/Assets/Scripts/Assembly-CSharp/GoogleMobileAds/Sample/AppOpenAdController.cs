using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Sample
{
	[AddComponentMenu("GoogleMobileAds/Samples/AppOpenAdController")]
	public class AppOpenAdController : MonoBehaviour
	{
		private const string _adUnitId = "ca-app-pub-8343092908723618/8065485758";

		private readonly TimeSpan TIMEOUT;

		private DateTime _expireTime;

		private AppOpenAd _appOpenAd;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void LoadAd()
		{
		}

		public void ShowAd()
		{
		}

		public void DestroyAd()
		{
		}

		public void LogResponseInfo()
		{
		}

		private void OnAppStateChanged(AppState state)
		{
		}

		private void RegisterEventHandlers(AppOpenAd ad)
		{
		}
	}
}
