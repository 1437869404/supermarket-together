using UnityEngine;
using __Project__.Scripts.ControllerInputModule;

public class WarningScreen : MonoBehaviour
{
	private bool m_CameraControllerEnabled;

	private bool m_MovementControllerEnabled;

	private bool m_isShowing;

	[SerializeField]
	private GamePadUIPanel m_gamePadUIPanel;

	public bool Show
	{
		set
		{
		}
	}
}
