using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MyBox;
using ShellanderGames.WeaponWheel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace __Project__.Scripts.UI
{
	public class WeaponWheelController : Singleton<WeaponWheelController>
	{
		[CompilerGenerated]
		private sealed class _003CDelayedClosed_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WeaponWheelController _003C_003E4__this;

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
			public _003CDelayedClosed_003Ed__11(int _003C_003E1__state)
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

		public float closeDelay;

		[SerializeField]
		private Image m_ScannerClosedImage;

		[SerializeField]
		private Image m_ScannerImage;

		[SerializeField]
		private TMP_Text m_ScannerText;

		[SerializeField]
		private TMP_Text m_ScannerLockedText;

		private SgWeaponWheel m_WeaponWheel;

		public bool IsWheelInteraction => false;

		private void Start()
		{
		}

		public void OnOpened()
		{
		}

		public void OnClosed()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedClosed_003Ed__11))]
		private IEnumerator DelayedClosed()
		{
			return null;
		}

		public void OnToolSelected(SgSliceController sliceController)
		{
		}
	}
}
