using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCheckNetworkTimeOut_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenuManager _003C_003E4__this;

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
		public _003CCheckNetworkTimeOut_003Ed__14(int _003C_003E1__state)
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

	public static MainMenuManager Instance;

	[SerializeField]
	private Button m_ContinueButton;

	[SerializeField]
	private GameObject m_ApproveNewGameMenu;

	public GameObject firstSelectedObject;

	public GameObject NetworkPanel;

	public GameObject removeADBtn;

	public Button infoBtn;

	public InfoPanel infoPanel;

	public bool isMultiSave;

	private void Awake()
	{
	}

	private void OnInfoBtnClick()
	{
	}

	private void Start()
	{
	}

	public void RemoveADBtn()
	{
	}

	public void showNetworkTips()
	{
	}

	[IteratorStateMachine(typeof(_003CCheckNetworkTimeOut_003Ed__14))]
	private IEnumerator CheckNetworkTimeOut()
	{
		return null;
	}

	public void DisapproveNewGame()
	{
	}

	public void Continue()
	{
	}

	public void TryNewGame()
	{
	}

	public void NewGame()
	{
	}

	public void Settings()
	{
	}

	public void Quit()
	{
	}

	public void MoreFunBtnClick()
	{
	}

	public void showYinsiDialog()
	{
	}

	public void Update()
	{
	}
}
