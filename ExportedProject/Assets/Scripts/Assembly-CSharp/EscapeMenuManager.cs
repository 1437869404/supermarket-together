using UnityEngine;
using __Project__.Scripts.ControllerInputModule;

public class EscapeMenuManager : MonoBehaviour
{
	[SerializeField]
	private GameObject m_Menu;

	[SerializeField]
	private SettingsMenuManager m_SettingsMenu;

	public GameObject firstObject;

	public GamePadUIPanel gamepadPanel;

	public bool isSaving;

	private bool m_Paused;

	private bool m_SubscribedOnCancel;

	private bool OpenEscapeMenu
	{
		set
		{
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void Continue()
	{
	}

	public void Settings()
	{
	}

	public void Save()
	{
	}

	public void MainMenu()
	{
	}

	public void Quit()
	{
	}

	private void Pause()
	{
	}

	private void RemoveInputListeners()
	{
	}
}
