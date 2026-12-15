using UnityEngine;
using UnityEngine.EventSystems;

namespace __Third_Party__.Gamepad_UI_Module.Runtime
{
	public class GamepadUIInputModule : BaseInputModule
	{
		[SerializeField]
		private float moveRepeatDelay;

		[SerializeField]
		private float moveRepeatRate;

		private NavigationModel _navigationState;

		private ButtonEventData _buttonData;

		private ButtonAxisEventData _buttonAxisData;

		public override void Process()
		{
		}

		public static MoveDirection GetMoveDirection(Vector2 vector)
		{
			return MoveDirection.Left;
		}

		private void ProcessNavigation(ref NavigationModel navigationState)
		{
		}
	}
}
