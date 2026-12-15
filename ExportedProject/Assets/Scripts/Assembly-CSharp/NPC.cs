using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CMoveTo_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NPC _003C_003E4__this;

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
		public _003CMoveTo_003Ed__10(int _003C_003E1__state)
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

	[SerializeField]
	private Animator m_Animator;

	[SerializeField]
	private NavMeshAgent m_Agent;

	private WaypointNavigator m_WaypointNavigator;

	public WaypointNavigator WaypointNavigator
	{
		set
		{
		}
	}

	public float Speed
	{
		set
		{
		}
	}

	private void Update()
	{
	}

	public void SetDestination(Vector3 target)
	{
	}

	[IteratorStateMachine(typeof(_003CMoveTo_003Ed__10))]
	private IEnumerator MoveTo(Vector3 target)
	{
		return null;
	}
}
