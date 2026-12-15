using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MyBox;
using UnityEngine;

public class OnboardingManager : Singleton<OnboardingManager>
{
	[CompilerGenerated]
	private sealed class _003CShowTabletWarningWithDelay_003Ed__76 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OnboardingManager _003C_003E4__this;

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
		public _003CShowTabletWarningWithDelay_003Ed__76(int _003C_003E1__state)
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

	public bool SkipOnboarding;

	public const int OrderGoods = 0;

	public const int PickUpBoxes = 1;

	public const int PlaceProducts = 2;

	public const int TrashBin = 3;

	public const int SetPrice = 4;

	public const int OpenStore = 5;

	public const int WaitForCustomer = 6;

	public const int InteractCheckout = 7;

	public const int Scan = 8;

	public const int TakePayment = 9;

	public const int CollectChange = 10;

	public const int ApproveCheckout = 11;

	public const int WaitForSecondCustomer = 12;

	public const int CompleteScanning = 13;

	public const int TakeCreditCard = 14;

	public const int InteractWithCardReader = 15;

	public const int EnterExactTotal = 16;

	public const int ApproveCardReader = 17;

	public const int StepCount = 18;

	[Separator("Onboarding Indicators", false)]
	[SerializeField]
	private GameObject[] m_OrderGoodsStep;

	[SerializeField]
	private GameObject[] m_PickUpBoxStep;

	[SerializeField]
	private GameObject[] m_PlaceProductsStep;

	[SerializeField]
	private GameObject[] m_TrashBinStep;

	[SerializeField]
	private GameObject[] m_SetPriceStep;

	[SerializeField]
	private GameObject[] m_OpenStoreStep;

	[SerializeField]
	private GameObject[] m_WaitForCustomerStep;

	[SerializeField]
	private GameObject[] m_InteractCheckoutStep;

	[Space]
	[SerializeField]
	private GameObject[] m_ScanStep;

	[SerializeField]
	private GameObject[] m_TakePaymentStep;

	[SerializeField]
	private GameObject[] m_CollectChangeStep;

	[SerializeField]
	private GameObject[] m_ApproveChecoputStep;

	[Space]
	[SerializeField]
	private GameObject[] m_WaitForSecondCustomerStep;

	[SerializeField]
	private GameObject[] m_CompleteScanningStep;

	[SerializeField]
	private GameObject[] m_TakeCreditCardStep;

	[SerializeField]
	private GameObject[] m_InteractWithCardReaderStep;

	[SerializeField]
	private GameObject[] m_EnterExactTotalStep;

	[SerializeField]
	private GameObject[] m_ApproveCardReaderStep;

	[Separator("Components", false)]
	[SerializeField]
	private Transform m_FirstCustomerPosition;

	[SerializeField]
	private Transform m_SetPriceIndicator;

	[SerializeField]
	private Vector3 m_SetPriceIndicatorOffset;

	[Separator("Lights Tutorial", false)]
	[SerializeField]
	private GameObject m_LightsTutorial;

	[SerializeField]
	private int m_TimeToShowLightsTutorial;

	[SerializeField]
	private bool m_AM;

	[Separator("Warning Screens", false)]
	[SerializeField]
	private WarningScreen m_WelcomeScreen;

	[SerializeField]
	private WarningScreen m_ExpensesScreen;

	[SerializeField]
	private WarningScreen m_OverChangeScreen;

	[SerializeField]
	private WarningScreen m_TabletScreen;

	[SerializeField]
	private float m_DelayToShowOverChangeScreen;

	public CanvasGroup canvasGroup;

	private bool m_ShowingLightsTutorial;

	public Action onOnboardingCompleted;

	public int Step
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool Lights
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool OverChange
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ShowingLights => false;

	public bool Completed => false;

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	public void NextStep(float waitForNextStep = 0f, bool calledFromLoad = false)
	{
	}

	public void FinishStep(int step)
	{
	}

	private void EnableIndicator(GameObject[] objects, bool enable)
	{
	}

	private void NewDayStarted()
	{
	}

	private void CheckForLightsTutorialTime()
	{
	}

	private void OnDayCycleDisabled()
	{
	}

	public void ShowLightsTutorial(bool show)
	{
	}

	public void ShowOverChangeWarning()
	{
	}

	public void ShowTabletWarning()
	{
	}

	[IteratorStateMachine(typeof(_003CShowTabletWarningWithDelay_003Ed__76))]
	private IEnumerator ShowTabletWarningWithDelay()
	{
		return null;
	}
}
