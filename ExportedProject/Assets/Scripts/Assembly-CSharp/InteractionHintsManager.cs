using System.Collections.Generic;
using MyBox;
using UnityEngine;
using UnityEngine.Localization.Components;

public class InteractionHintsManager : Singleton<InteractionHintsManager>
{
	[SerializeField]
	private InputActionName m_InputActionName;

	[SerializeField]
	private Transform m_HintsWindow;

	[SerializeField]
	private LocalizeStringEvent m_HintTextPrefab;

	public bool isGamepadConnected;

	private Dictionary<int, LocalizeStringEvent> Hints;

	private RectTransform m_HintWindowDefaultRectPosition;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void OnGamePadConnected(bool isConnected)
	{
	}

	public void AddHint(InputActionID actionID, string actionName, string localizationEntryKey)
	{
	}

	public void AddHint(InputActionID actionID, string actionName, string localizationEntryKey, bool isOnlyGamepad)
	{
	}

	public void AddHintOnlyGamepad(InputActionID actionID, string actionName, string localizationEntryKey)
	{
	}

	public void UpdateHints(bool isConnected)
	{
	}

	public void RemoveHint(InputActionID actionID)
	{
	}

	public void Clear()
	{
	}

	private void UpdateVisibility()
	{
	}

	public void MoveHintWindow(bool IsLeft)
	{
	}
}
