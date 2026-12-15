using System.Collections.Generic;
using MyBox;
using UnityEngine;

public class EntranceManager : Singleton<EntranceManager>
{
	[SerializeField]
	private List<EntranceVariantHolder> m_Entrances;

	private int m_CurrentEntranceID;

	private void Start()
	{
	}

	public void ChangeEntranceVisual(int ID)
	{
	}

	public bool ApplyEntranceChanges()
	{
		return false;
	}

	public void ResetEntrance()
	{
	}

	public void OnClick_Next()
	{
	}

	public void OnClick_Previous()
	{
	}
}
