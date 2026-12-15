using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace TurnTheGameOn.SimpleTrafficSystem
{
	public class AITrafficLightManager : MonoBehaviour
	{
		[Serializable]
		public struct TrafficLightCycle
		{
			public float greenTimer;

			public float yellowTimer;

			public float redtimer;

			public AITrafficLight[] trafficLights;
		}

		[CompilerGenerated]
		private sealed class _003CStartTrafficLightCycles_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AITrafficLightManager _003C_003E4__this;

			private int _003Ci_003E5__2;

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
			public _003CStartTrafficLightCycles_003Ed__4(int _003C_003E1__state)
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

		public TrafficLightCycle[] trafficLightCycles;

		private void Start()
		{
		}

		private void EnableRedLights()
		{
		}

		[IteratorStateMachine(typeof(_003CStartTrafficLightCycles_003Ed__4))]
		private IEnumerator StartTrafficLightCycles()
		{
			return null;
		}
	}
}
