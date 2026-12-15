using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ES3SlotManager : MonoBehaviour
{
	[Tooltip("Shows a confirmation if this slot already exists when we select it.")]
	public bool showConfirmationIfExists;

	[Tooltip("Whether the Create new slot button should be visible.")]
	public bool showCreateSlotButton;

	[Space(16f)]
	[Tooltip("The name of a scene to load after the user chooses a slot.")]
	public string loadSceneAfterSelectSlot;

	[Space(16f)]
	[Tooltip("An event called after a slot is selected, but before the scene specified by loadSceneAfterSelectSlot is loaded.")]
	public UnityEvent onAfterSelectSlot;

	[Space(16f)]
	[Tooltip("The subfolder we want to store our save files in. If this is a relative path, it will be relative to Application.persistentDataPath.")]
	public string slotDirectory;

	[Tooltip("The extension we want to use for our save files.")]
	public string slotExtension;

	[Space(16f)]
	[Tooltip("The template we'll instantiate to create our slots.")]
	public GameObject slotTemplate;

	[Tooltip("The dialog box for creating a new slot.")]
	public GameObject createDialog;

	[Tooltip("The dialog box for displaying an error to the user.")]
	public GameObject errorDialog;

	public static string selectedSlotPath;

	protected List<GameObject> slots;

	private static DateTime falseDateTime;

	protected virtual void OnEnable()
	{
	}

	protected virtual void InstantiateSlots()
	{
	}

	public virtual GameObject InstantiateSlot(string slotName, DateTime timestamp)
	{
		return null;
	}

	public virtual void ShowErrorDialog(string errorMessage)
	{
	}

	public virtual void Close()
	{
	}

	protected virtual void DestroySlots()
	{
	}

	public virtual string GetSlotPath(string slotName)
	{
		return null;
	}
}
