using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using __Project__.Scripts.ControllerInputModule;
using __Project__.Scripts.UI;

namespace __Project__.Scripts.Computer
{
	public class Computer : MonoBehaviour, IInteractable
	{
		[SerializeField]
		private GameObject m_PCCam;

		[SerializeField]
		private Transform m_PlayerPosition;

		[SerializeField]
		private FurniturePlacingMode m_PlacingMode;

		[SerializeField]
		private DesktopCanvas m_DesktopCanvas;

		[SerializeField]
		private PricingProductViewer m_PricingProductViewer;

		[SerializeField]
		private GameObject m_ComputerScreen;

		private bool m_IsOpen;

		private TransformData m_TransformData;

		[SerializeField]
		private GamePadUIPanel m_rootGamepadPanel;

		public Button lastOpenedTabButton;

		private List<CustomDropdown> m_Dropdowns;

		private List<NumpadSystem> m_Numpads;

		private List<VirtualKeyboard> m_Keyboards;

		[SerializeField]
		private List<GamePadUIPanel> m_gamePadUIPanels;

		public InteractactableType Type => InteractactableType.BOX;

		public bool ContinousInteraction => false;

		public bool OpenPC
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public string InstantInteractionHint => null;

		public string HoldingInteractionHint => null;

		public string SecondInteractionHint => null;

		public string RepairInteractionHint => null;

		public bool NeedRepair { get; set; }

		public InteractionType InteractionType => InteractionType.INSTANT;

		private void Start()
		{
		}

		public void SwitchScreen(bool isOpen)
		{
		}

		public bool InstantInteract()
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

		public void Back()
		{
		}

		public void FindDropdowns()
		{
		}

		public void CloseDropdowns()
		{
		}

		private void FindVirtualKeyboards()
		{
		}

		private void CloseNumpads()
		{
		}

		private void CloseKeyboards()
		{
		}

		public void CloseUIPanels()
		{
		}

		public void GamepadBack()
		{
		}

		private void HighlightLastSelectedTab()
		{
		}

		public void StartPlacingMode()
		{
		}

		public void PlaceComputer()
		{
		}

		public bool CustomInteract()
		{
			return false;
		}
	}
}
