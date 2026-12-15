using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class MissionSystem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedObjectiveCheck_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MissionSystem _003C_003E4__this;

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
		public _003CDelayedObjectiveCheck_003Ed__62(int _003C_003E1__state)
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
	private GameObject m_CheckoutObjectiveCanvas;

	[SerializeField]
	private TMP_Text m_CheckoutObjectiveCounter;

	[SerializeField]
	private int m_CheckoutObjectiveGoal;

	[SerializeField]
	private GameObject m_ShelfObjectiveCanvas;

	[SerializeField]
	private TMP_Text m_ShelfObjectiveCounter;

	[SerializeField]
	private int m_ShelfObjectiveGoal;

	[SerializeField]
	private GameObject m_LicenseObjectiveCanvas;

	[SerializeField]
	private TMP_Text m_LicenseObjectiveCounter;

	[SerializeField]
	private int m_LicenseObjectiveGoal;

	[SerializeField]
	private GameObject m_SecitonObjectiveCanvas;

	[SerializeField]
	private TMP_Text m_SecitonObjectiveCounter;

	[SerializeField]
	private int m_SecitonObjectiveGoal;

	[SerializeField]
	private GameObject m_NameObjectiveCanvas;

	[SerializeField]
	private TMP_Text m_NameObjectiveCounterText;

	[SerializeField]
	private GameObject m_PaintObjectiveCanvas;

	[SerializeField]
	private TMP_Text m_PaintObjectiveCounterText;

	[SerializeField]
	private int m_PaintObjectiveGoal;

	[SerializeField]
	private GameObject m_TabletBuyObjectiveCanvas;

	[SerializeField]
	private TMP_Text m_TabletBuyObjectiveCounterText;

	[SerializeField]
	private GameObject m_TabletOrderObjectiveCanvas;

	[SerializeField]
	private TMP_Text m_TabletOrderObjectiveCounterText;

	[Space]
	[SerializeField]
	private Color m_CompletedObjectiveTextColor;

	[SerializeField]
	private float m_CompletedObjectiveLifetime;

	public CanvasGroup canvasGroup;

	public static MissionSystem ins;

	public bool CompletedCheckoutObjective => false;

	public bool CompletedShelfObjective => false;

	public bool CompletedLicenseObjective => false;

	public bool CompletedSectionObjective => false;

	public bool CompletedNameObjective => false;

	public bool IsShow
	{
		set
		{
		}
	}

	public bool CompletedPaintObjective => false;

	public bool CompletedTabletBuyObjective => false;

	public bool CompletedTabletOrderObjective => false;

	private void Start()
	{
	}

	private void StartCheckoutObjective()
	{
	}

	private void OnCheckoutCompleted()
	{
	}

	private void StartShelfObjective()
	{
	}

	private void OnShelfObjectiveCompleted()
	{
	}

	private void StartLicenseObjective()
	{
	}

	private void OnLicensePurchased(int _)
	{
	}

	private void StartSectionObjective()
	{
	}

	private void OnSectionPurchased(int _)
	{
	}

	private void StartNameObjective()
	{
	}

	private void OnNameChanged()
	{
	}

	private void StartPaintObjective()
	{
	}

	private void OnWallPainted()
	{
	}

	private void StartTabletBuyObjective()
	{
	}

	private void OnTabletBought()
	{
	}

	private void StartTabletOrderObjective()
	{
	}

	private void OnTabletOrdered()
	{
	}

	private bool CheckIfObjectiveCompleted(int goal, int current, TMP_Text counterText)
	{
		return false;
	}

	private void OnObjectiveCompleted()
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedObjectiveCheck_003Ed__62))]
	private IEnumerator DelayedObjectiveCheck()
	{
		return null;
	}

	public void LookForNewObjectiveInt(int _)
	{
	}

	public void LookForNewObjective()
	{
	}

	private void OnDestroy()
	{
	}
}
