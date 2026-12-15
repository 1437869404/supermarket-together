using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Samples;
using UnityEngine;
using UnityEngine.Advertisements;

public class GoogleMobileAdsController2 : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener, IUnityAdsInitializationListener
{
	public static GoogleMobileAdsController2 _instance;

	private InterstitialAd interstitial_0;

	private InterstitialAd interstitial_1;

	private InterstitialAd interstitial_2;

	private RewardedAd rewardedAd;

	private BannerView _bannerView;

	private AppOpenAd _appOpenAd;

	private float Timer;

	[NonSerialized]
	public string urlJsonString;

	[NonSerialized]
	public int time_interval;

	[NonSerialized]
	public int MenuAdsCount;

	[NonSerialized]
	public int rewardedIndexAD;

	private static bool? _isInitialized;

	[SerializeField]
	[Tooltip("Controller for the Google User Messaging Platform (UMP) Unity plugin.")]
	public GoogleMobileAdsConsentController _consentController;

	[NonSerialized]
	public string adCounttype;

	private string Unity_GameId;

	private string Unity_InterstitialAId;

	private string Unity_RewardedVideoId;

	private string Unity_BannerAdsShowId;

	private string Admob_appId;

	private string Admob_banner00_Id;

	private string interstitial_0_Id;

	private string interstitial_1_Id;

	private string interstitial_2_Id;

	private string Admob_OpenAds__Id;

	private string Admob_Rewarded_Id;

	public Action buyAction;

	public void Awake()
	{
	}

	private void HandleInitCompleteAction(InitializationStatus initstatus)
	{
	}

	public void Start()
	{
	}

	public void delayShowBanner()
	{
	}

	public void OnAppStateChanged(AppState state)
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

	public void SetADBuy(Action action)
	{
	}

	public void ADSuccessCallBack(string str = "")
	{
	}

	public void Update()
	{
	}

	public void CreateBannerView()
	{
	}

	public void LoadBannerAd()
	{
	}

	public void ShowBannerAd()
	{
	}

	public void HideBannerAd()
	{
	}

	public void DestroyBannerAd()
	{
	}

	public void LogResponseInfo()
	{
	}

	private void ListenToBannerAdEvents()
	{
	}

	public void DestroyAd2()
	{
	}

	public void DestroyAd1()
	{
	}

	public void DestroyAd0()
	{
	}

	private void RegisterEventHandlers(InterstitialAd ad)
	{
	}

	public void RequestInterstitial2()
	{
	}

	public void RequestInterstitial1()
	{
	}

	public void RequestInterstitial0()
	{
	}

	public void ShowAd()
	{
	}

	public void DestroyRewardAd()
	{
	}

	public void initRewardedAd()
	{
	}

	private void RegisterRewardEventHandlers(RewardedAd ad)
	{
	}

	public void ShowRewardedAd(int strint)
	{
	}

	public void OnUnityAdsDidFinish(string placementId, ShowResult showResult)
	{
	}

	public void OnUnityAdsReady(string placementId)
	{
	}

	public void OnUnityAdsDidError(string message)
	{
	}

	public void OnUnityAdsDidStart(string placementId)
	{
	}

	public void OnUnityAdsAdLoaded(string adUnitId)
	{
	}

	public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message)
	{
	}

	public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message)
	{
	}

	public void OnUnityAdsShowStart(string adUnitId)
	{
	}

	public void OnUnityAdsShowClick(string adUnitId)
	{
	}

	public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState)
	{
	}

	public void OnInitializationComplete()
	{
	}

	public void OnInitializationFailed(UnityAdsInitializationError error, string message)
	{
	}

	private void onInterstitialLoadedEvent()
	{
	}

	private void onInterstitialFailedEvent(string errorMsg)
	{
	}

	private void onInterstitialShownEvent()
	{
	}

	private void onInterstitialShownFailedEvent(string adUnitId)
	{
	}

	private void onInterstitialClickedEvent()
	{
	}

	private void onInterstitialDismissedEvent()
	{
	}

	public void RewardedSuccessAds()
	{
	}
}
