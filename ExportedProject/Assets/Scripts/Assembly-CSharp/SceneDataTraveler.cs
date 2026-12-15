using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneDataTraveler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CNewGameEnumerator_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SceneDataTraveler _003C_003E4__this;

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
		public _003CNewGameEnumerator_003Ed__3(int _003C_003E1__state)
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

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void IsNewGameTraveler(Scene scene, LoadSceneMode loadSceneMode)
	{
	}

	[IteratorStateMachine(typeof(_003CNewGameEnumerator_003Ed__3))]
	private IEnumerator NewGameEnumerator()
	{
		return null;
	}

	private void NewGameCheck()
	{
	}
}
