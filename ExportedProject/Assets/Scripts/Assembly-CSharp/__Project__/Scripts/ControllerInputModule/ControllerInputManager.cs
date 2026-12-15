using System;
using System.Collections.Generic;
using MyBox;
using UnityEngine;

namespace __Project__.Scripts.ControllerInputModule
{
	public class ControllerInputManager : Singleton<ControllerInputManager>
	{
		public Action<bool> gamePadConnected;

		public bool isConsoleTest;

		public Material outlineMaterial;

		[HideInInspector]
		public bool willShowHighlight;

		[HideInInspector]
		public List<GamepadUISelectable> allCreatedSelectables;

		public GamePadUIPanel lastComputerPanel;

		private bool m_isControllerConnected;

		private GameObject m_previousSelectedObject;

		public bool IsControllerConnected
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

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void DeselectPreviousSelectedObject(GameObject currentSelected)
		{
		}

		public void SetHighlightPosition(GamepadUISelectable selectable)
		{
		}

		private void SwitchHighlightObject(bool isGamepad)
		{
		}
	}
}
