using MyBox;
using UnityEngine;
using UnityEngine.Localization;

public class EmployeeInteractionText : Singleton<EmployeeInteractionText>
{
	[SerializeField]
	private InGameTextIndicator m_BoostIndicator;

	[SerializeField]
	private Transform m_IndicatorPosition;

	[SerializeField]
	private LocalizedString m_LocalizeKey;

	[SerializeField]
	private LocalizedString m_LocalizeKey2;

	public void ShowIndicator(bool enoughMoney = true)
	{
	}
}
