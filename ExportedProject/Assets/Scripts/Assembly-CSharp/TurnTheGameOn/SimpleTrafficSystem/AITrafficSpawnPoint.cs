using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace TurnTheGameOn.SimpleTrafficSystem
{
	public class AITrafficSpawnPoint : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CRegisterSpawnPoint_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AITrafficSpawnPoint _003C_003E4__this;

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
			public _003CRegisterSpawnPoint_003Ed__20(int _003C_003E1__state)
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

		public AITrafficWaypoint waypoint;

		public Material runtimeMaterial;

		public bool isTrigger { get; private set; }

		public bool isVisible { get; private set; }

		public Transform transformCached { get; private set; }

		public int assignedIndex { get; private set; }

		private void OnEnable()
		{
		}

		private void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CRegisterSpawnPoint_003Ed__20))]
		private IEnumerator RegisterSpawnPoint()
		{
			return null;
		}

		private void OnBecameInvisible()
		{
		}

		private void OnBecameVisible()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerStay(Collider other)
		{
		}

		private void OnTriggerExit(Collider other)
		{
		}

		public bool CanSpawn()
		{
			return false;
		}
	}
}
