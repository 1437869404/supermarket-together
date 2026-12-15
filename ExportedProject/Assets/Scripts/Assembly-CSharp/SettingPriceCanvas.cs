using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MyBox;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class SettingPriceCanvas : Singleton<SettingPriceCanvas>
{
	[CompilerGenerated]
	private sealed class _003CDelayedEnableInput_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SettingPriceCanvas _003C_003E4__this;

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
		public _003CDelayedEnableInput_003Ed__23(int _003C_003E1__state)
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
	private PricingInteraction m_PricingInteraction;

	[SerializeField]
	private GameObject m_Menu;

	[Separator("UI", false)]
	[SerializeField]
	private Image m_ProductIcon;

	[SerializeField]
	private TMP_Text m_ProductName;

	[SerializeField]
	private TMP_Text m_AvgCostText;

	[SerializeField]
	private LocalizeStringEvent m_MarketPrice;

	[SerializeField]
	private TMP_Text m_MarketPriceText;

	[SerializeField]
	private TMP_Text m_ProfitText;

	[SerializeField]
	private Color m_ProfitColor;

	[SerializeField]
	private Color m_LossColor;

	[SerializeField]
	private TMP_InputField m_PriceInput;

	[SerializeField]
	private NumpadSystem m_gamepadNumpadSystem;

	private PriceTag m_CurrentPriceTag;

	private int m_CurrentProductID;

	private bool m_enabled;

	[SerializeField]
	private TMP_Text m_PriceText;

	public bool Enable
	{
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void StartSetPrice(string input)
	{
	}

	public void OpenMenu(PriceTag priceTag)
	{
	}

	public void CloseMenu()
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedEnableInput_003Ed__23))]
	private IEnumerator DelayedEnableInput()
	{
		return null;
	}

	private void SwitchNumpad(bool isGamepad)
	{
	}

	private void SetPrice(string input)
	{
	}

	public void SetPriceGamepad()
	{
	}

	private void UpdateProfit(float newPrice = -1f)
	{
	}

	private void OnDestroy()
	{
	}
}
