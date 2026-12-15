using MyBox;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : Singleton<SettingsMenuManager>
{
	[SerializeField]
	private GameObject m_Menu;

	public bool isMenuScene;

	[SerializeField]
	private Slider m_SoundSetting;

	[SerializeField]
	private Slider m_MouseSensitivitySetting;

	[SerializeField]
	private Toggle fpsTog1;

	[SerializeField]
	private Toggle fpsTog2;

	[SerializeField]
	private Toggle fpsTog3;

	[SerializeField]
	private Toggle GraphiscTog1;

	[SerializeField]
	private Toggle GraphiscTog2;

	[SerializeField]
	private Toggle GraphiscTog3;

	private SaveManager.SettingsContainer m_Settings;

	private Resolution[] m_Resolutions;

	private bool m_ChangingLocale;

	public bool Enable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	public void SetSound(float sound)
	{
	}

	public void SetSensitivity(float sensitivity)
	{
	}

	public void SetLanguage(int languageIndex)
	{
	}

	public void UpdateXF()
	{
	}

	private void LoadSettings()
	{
	}
}
