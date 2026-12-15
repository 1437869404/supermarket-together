using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class RestockerItem : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	private RestockerSO m_RestockerSetup;

	[Header("Components")]
	[SerializeField]
	private LocalizeStringEvent m_RestockerName;

	[SerializeField]
	private LocalizeStringEvent m_LocalizedDailyWageText;

	[SerializeField]
	private TMP_Text m_DailyWageText;

	[SerializeField]
	private LocalizeStringEvent m_LocalizedHiringCostText;

	[SerializeField]
	private TMP_Text m_HiringCostText;

	[SerializeField]
	private LocalizeStringEvent m_LocalizedStorageObjectiveText;

	[SerializeField]
	private TMP_Text m_StorageObjectiveText;

	[SerializeField]
	private LocalizeStringEvent m_LocalizedRackObjectiveText;

	[SerializeField]
	private TMP_Text m_RackObjectiveText;

	[SerializeField]
	private LocalizeStringEvent m_LocalizedRequiredStoreLevelText;

	[SerializeField]
	private TMP_Text m_RequiredStoreLevelText;

	[SerializeField]
	private Button m_HireButton;

	[SerializeField]
	private Button m_FireButton;

	[SerializeField]
	private RestockerManagementUI m_ManagementUI;

	[SerializeField]
	private GameObject m_RequirementsPanel;

	[SerializeField]
	private GameObject m_SettingsPanel;

	[Header("Colors")]
	[SerializeField]
	private Color m_CompletedRequirementColor;

	[SerializeField]
	private Color m_IncompletedRequirementColor;

	private bool m_Hired;

	private bool PurchasedRack => false;

	private bool ReachedRequiredLevel => false;

	private bool Hired
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void OnEnable()
	{
	}

	private void SetRestockerManagmentData()
	{
	}

	private void Start()
	{
	}

	public void Hire()
	{
	}

	public void Fire()
	{
	}

	public void SwitchForGamepad()
	{
	}

	private void Setup()
	{
	}

	private void UpdateStorageObjective()
	{
	}

	private void UpdateRackObjective()
	{
	}

	private void UpdateRequiredStoreLevel(bool _)
	{
	}

	private void MoneyChanged(float _amount, MoneyManager.TransitionType _type)
	{
	}
}
