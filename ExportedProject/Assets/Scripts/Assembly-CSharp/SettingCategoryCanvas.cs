using MyBox;
using UnityEngine;
using __Project__.Scripts.UI;

public class SettingCategoryCanvas : Singleton<SettingCategoryCanvas>
{
	[SerializeField]
	private GameObject m_Menu;

	[SerializeField]
	private CategoryNameOverlay m_CategoryOverlay;

	private bool m_enabled;

	public bool Enable
	{
		set
		{
		}
	}

	private void Start()
	{
	}

	public void OpenMenu()
	{
	}

	public void CloseMenu()
	{
	}

	private void SetCategory(string input)
	{
	}
}
