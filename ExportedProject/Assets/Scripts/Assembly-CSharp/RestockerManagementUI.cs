using UnityEngine;
using UnityEngine.UI;

public class RestockerManagementUI : MonoBehaviour
{
	[SerializeField]
	private RestockerManagementData data;

	[SerializeField]
	private ToggleSwitch m_IsActiveToggle;

	[SerializeField]
	private ToggleSwitch m_UseUnlabeledRacksToggle;

	[SerializeField]
	private Button m_UpdateRackBtn;

	private void Awake()
	{
	}

	public void OnRestockerUpdateClick()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void SetRestockerData(RestockerManagementData _data)
	{
	}

	public void OnIsActiveToggleChange(bool isOn)
	{
	}

	public void OnUseUnlabeledRacksToggleChange(bool isOn)
	{
	}

	public void SetActive(bool isActive)
	{
	}
}
