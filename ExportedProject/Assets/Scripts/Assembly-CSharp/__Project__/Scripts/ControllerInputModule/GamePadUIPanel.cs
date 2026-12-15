using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace __Project__.Scripts.ControllerInputModule
{
	public class GamePadUIPanel : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDelayedInitialize_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GamePadUIPanel _003C_003E4__this;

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
			public _003CDelayedInitialize_003Ed__14(int _003C_003E1__state)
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

		public GamePadUIPanel parentPanel;

		public GameObject firstSelected;

		public bool focusOverride;

		[HideInInspector]
		public List<GamepadUIHandler> handlers;

		[SerializeField]
		public bool m_isComputerPanel;

		private bool m_isFocused;

		public bool IsFocused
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

		private void OnGamepadConnected(bool isGamepad)
		{
		}

		public void Initialize()
		{
		}

		private void OnEnable()
		{
		}

		public void OpenPanel()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedInitialize_003Ed__14))]
		private IEnumerator DelayedInitialize()
		{
			return null;
		}

		public void ClosePanel(bool isFromRoot = false)
		{
		}

		public void FullClose()
		{
		}

		public void CloseHandlers()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
