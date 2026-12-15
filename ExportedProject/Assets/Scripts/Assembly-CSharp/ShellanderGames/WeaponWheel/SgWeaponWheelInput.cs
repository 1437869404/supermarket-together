using UnityEngine;

namespace ShellanderGames.WeaponWheel
{
	public class SgWeaponWheelInput : SgGenericInput
	{
		private CanvasGroup canvasGroup;

		[Tooltip("Use your own existing player input")]
		public bool useExistingPlayerInput;

		[Tooltip("Action map name in your player input settings")]
		public string playerInputActionMapName;

		private static readonly string m_GamepadConfirmActionName;

		private static readonly string m_MousePointerActionName;

		private static readonly string m_GamepadStickActionName;

		private static readonly string m_ShowWeaponWheelActionName;

		private bool m_IsToggleWheelButtonPressed;

		private CanvasGroup CanvasGroup => null;

		protected override bool IsToggleWheelButtonPressed => false;

		protected override bool WasToggleWheelButtonPressedNow => false;

		protected override bool WasGamepadConfirmButtonPressedNow => false;

		protected override bool WasGamepadConfirmButtonReleasedNow => false;

		protected override bool IsPointerActionEnabled => false;

		protected override Vector2 CurrentPointerValue => default;

		protected override void Update()
		{
		}

		public override void ResetComponent()
		{
		}

		protected override bool WasDigitPressedNow(int digit)
		{
			return false;
		}
	}
}
