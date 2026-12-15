using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MyBox;
using UnityEngine;
using UnityEngine.Localization.Components;
using __Project__.Scripts.Data;
using __Project__.Scripts.FloorPaintSystem;
using __Project__.Scripts.WallPaintSystem;

public class SaveManager : Singleton<SaveManager>
{
	[Serializable]
	public class ProgressionContainer
	{
		public List<int> UnlockedLicenses;

		public List<LoanData> LoanDatas;

		public float Money;

		public CartData CartData;

		public List<BoxData> BoxDatas;

		public List<FurnitureBoxData> FurnitureBoxDatas;

		public List<FurnitureBoxData> BucketBoxDatas;

		public List<DisplayData> DisplayDatas;

		public List<RackData> RackDatas;

		public List<CheckoutData> CheckoutDatas;

		public List<CategorySignData> CategorySignDatas;

		public DailyStatisticsData DailyStatisticsData;

		public List<FurnitureData> FurnitureDatas;

		public TransformData ComputerTransform;

		public float CurrentTime;

		public int CurrentDay;

		public int LastDayPricesChanged;

		public bool MysteryBox;

		public int CompletedCheckoutCount;

		public int CurrentStorePoint;

		public int CurrentStoreLevel;

		public int StoreUpgradeLevel;

		public bool IsStoreOpen;

		public int PaintedWallCount;

		public bool IsTabletBought;

		public bool IsTabletOrdered;

		public bool IsNewGame;
	}

	[Serializable]
	public class PriceContainer
	{
		public List<Pricing> Prices;

		public List<Pricing> PricesSetByPlayer;

		public List<Pricing> AverageCosts;

		public List<Pricing> DailyPriceChanges;

		public List<Pricing> PreviousPrices;

		public List<Pricing> PricingDatas;
	}

	[Serializable]
	public class SettingsContainer
	{
		public int LanguageSetting;

		public float MouseSensitivity;

		public float RotateSensitivity;

		public bool InvertYAxis;

		public bool InvertXAxis;

		public bool RunInBackground;

		public int QualitySetting;

		public int QualityBeforeCustomized;

		public string ResolutionSetting;

		public bool FullScreen;

		public int FOV;

		public bool VSync;

		public bool IsCustomSelected;

		public int TextureQuality;

		public int AntiAliasing;

		public int ShadowQuality;

		public int UpscalingFilter;

		public bool IsHDROpen;

		public bool IsPostProcessOpen;

		public float MasterVolume;

		public float MusicVolume;

		public float SFXVolume;

		public int TargetFrameRateIndex;

		public float GameSound;

		public int FPS;

		public bool AutoQualityDone;
	}

	[Serializable]
	public class OnboardingContaioner
	{
		public int Step;

		public bool LightsTutorial;

		public bool OverChange;

		public bool CompletedShelfObjective;

		public string Version;

		public bool CompletedNameObjective;
	}

	[Serializable]
	public class ExpensesData
	{
		public float CurrentDayBillAmount;

		public List<PlayerPaymentData> Bills;

		public List<PlayerPaymentData> Rents;

		public List<PlayerPaymentData> LoanRepayments;
	}

	[Serializable]
	public class EmployeesData
	{
		public List<int> CashiersData;

		public List<int> RestockersData;

		public List<int> CustomerHelpersData;

		public List<RestockerManagementData> RestockerManagementDatas;
	}

	[Serializable]
	public class StorageData
	{
		public bool Purchased;

		public int StorageLevel;
	}

	[Serializable]
	public class CustomizationContainer
	{
		public CustomizationData CustomizationData;

		public List<BucketSaveData> BucketSaveDataList;

		public List<FloorBoxData> FloorBoxSaveDataList;

		public List<PaintData> PaintDataList;

		public List<FloorSaveData> FloorSaveDataList;
	}

	[CompilerGenerated]
	private sealed class _003CNetTimeOutIE_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SaveManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CNetTimeOutIE_003Ed__40(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	private int m_MaxBackupCount;

	[Space]
	[SerializeField]
	private CanvasGroup m_SaveErrorUI;

	[SerializeField]
	private LocalizeStringEvent m_ErrorMessage;

	[SerializeField]
	private float m_ErrorInterval;

	public ProgressionContainer Progression;

	public SettingsContainer Settings;

	public OnboardingContaioner Onboarding;

	public PriceContainer Price;

	public ExpensesData Expenses;

	public EmployeesData Employees;

	public StorageData Storage;

	public CustomizationContainer Customization;

	private ES3Settings m_ES3Settings;

	private string m_CurrentSaveFilePath;

	private float m_LastErrorTime;

	public GameObject LoadGroup;

	private static bool restockerUpdate;

	private static bool purchaseMusic;

	private static bool purchasePaintFloor;

	private static bool purchaseEnterence;

	private static bool selfCheckoutUpdate;

	public bool HasProgression => false;

	public Action RestockerUpdateEvent { get; set; }

	public static bool RestockerUpdate
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Action<bool> PurchaseMusicEvent { get; set; }

	public static bool PurchaseMusic
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Action<bool> PurchasePaintFloorEvent { get; set; }

	public static bool PurchasePaintFloor
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Action<bool> PurchaseEnterenceEvent { get; set; }

	public static bool PurchaseEnterence
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Action<bool> SelfCheckoutUpdateEvent { get; set; }

	public static bool SelfCheckoutUpdate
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

	public void Save(bool isNewFile = true)
	{
	}

	public void SaveQuality()
	{
	}

	public void SaveSettings()
	{
	}

	public void Load()
	{
	}

	public void Clear()
	{
	}

	private void ShowSaveErrorMessage(string errorKey)
	{
	}

	private void DeleteOldestSaveWhenMaxed()
	{
	}

	public void OnRemoveAD()
	{
	}

	public void OnRestockerUpdate()
	{
	}

	public void OnPurchaseMusic()
	{
	}

	public void OnSelfCheckoutUpdate()
	{
	}

	public void OnPurchaseEnterence()
	{
	}

	public void OnPurchasePaintFloor()
	{
	}

	[IteratorStateMachine(typeof(_003CNetTimeOutIE_003Ed__40))]
	private IEnumerator NetTimeOutIE()
	{
		return null;
	}
}
