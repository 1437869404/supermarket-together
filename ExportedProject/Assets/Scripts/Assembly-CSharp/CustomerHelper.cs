using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class CustomerHelper : MonoBehaviour, IInteractable
{
	[CompilerGenerated]
	private sealed class _003CGoTo_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CustomerHelper _003C_003E4__this;

		public Vector3 target;

		public Quaternion rotation;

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
		public _003CGoTo_003Ed__65(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CMoveTo_003Ed__66 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CustomerHelper _003C_003E4__this;

		public Vector3 target;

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
		public _003CMoveTo_003Ed__66(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CRotateTo_003Ed__67 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CustomerHelper _003C_003E4__this;

		public Quaternion rotation;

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
		public _003CRotateTo_003Ed__67(int _003C_003E1__state)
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

	private const float m_RotationSmoothness = 5f;

	private const float m_RotatingTime = 0.3f;

	[SerializeField]
	private NavMeshAgent m_Agent;

	[SerializeField]
	private CustomerHelperAnimationController m_Animation;

	[SerializeField]
	private Animator m_Animator;

	[SerializeField]
	private BoostIndicator m_BoostIndicator;

	[SerializeField]
	private float m_BoostAmount;

	[SerializeField]
	private float m_BoostCost;

	private int m_CustomerHelperID;

	private int m_CurrentBoostLevel;

	private List<float> m_CustomerHelperScanIntervals;

	private List<float> m_CustomerHelperAnimationSpeeds;

	private List<float> m_CustomerHelperWalkingSpeeds;

	public bool isWalking;

	public float ScanningInterval;

	private List<Checkout> m_CheckoutsNeedsHelp;

	[HideInInspector]
	public Checkout checkoutToStay;

	public bool isHelping;

	public int CustomerHelperID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float CurrentScanSpeed => 0f;

	public float CurrentScanInterval => 0f;

	public BoostIndicator BoostIndicator => null;

	public InteractactableType Type => InteractactableType.BOX;

	public bool ContinousInteraction => false;

	public InteractionType InteractionType => InteractionType.INSTANT;

	public bool NeedRepair { get; set; }

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public string RepairInteractionHint => null;

	public Checkout CheckoutToHelp => null;

	public Vector3 HelpPosition => default;

	public Vector3 StandPosition => default;

	public Quaternion StandRotation => default;

	public float BtStopDistance => 0f;

	private void Start()
	{
	}

	public bool InstantInteract()
	{
		return false;
	}

	public bool CustomInteract()
	{
		return false;
	}

	public bool HoldingInteract()
	{
		return false;
	}

	public bool RepairInteract(bool isHold)
	{
		return false;
	}

	private void SetCustomerHelperBoost(int boostLevel)
	{
	}

	public void AddCheckoutToList(Checkout checkout)
	{
	}

	public void RemoveCheckoutFromList(Checkout checkout)
	{
	}

	public void StartHelping(Vector3 targetDestination, Quaternion targetRotation)
	{
	}

	public void StopHelping(Vector3 targetDestination, Quaternion targetRotation)
	{
	}

	[IteratorStateMachine(typeof(_003CGoTo_003Ed__65))]
	private IEnumerator GoTo(Vector3 target, Quaternion rotation)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMoveTo_003Ed__66))]
	private IEnumerator MoveTo(Vector3 target)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CRotateTo_003Ed__67))]
	private IEnumerator RotateTo(Quaternion rotation)
	{
		return null;
	}

	public void ScanAnimation()
	{
	}

	public void TakePaymentAnimation()
	{
	}

	public void ResetHelper(bool willDestroy = false)
	{
	}
}
