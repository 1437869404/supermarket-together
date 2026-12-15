using System.Collections.Generic;
using UnityEngine;

public class Display : MonoBehaviour, IInteractable
{
	[SerializeField]
	private DisplayType m_Type;

	[SerializeField]
	private FurniturePlacingMode m_PlacingMode;

	[SerializeField]
	private int m_ID;

	private DisplayData m_DisplayData;

	private DisplaySlot[] m_DisplaySlots;

	private Collider[] m_Colliders;

	public InteractactableType Type => InteractactableType.BOX;

	public DisplayType DisplayType => DisplayType.FREEZER;

	public DisplayData Data
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DisplaySlot RandomSlot => null;

	public bool ContinousInteraction => false;

	public InteractionType InteractionType => InteractionType.INSTANT;

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public string RepairInteractionHint => null;

	public bool NeedRepair { get; set; }

	public FurniturePlacingMode PlacingMode => null;

	public int ID => 0;

	private bool EnablePriceTagColliders
	{
		set
		{
		}
	}

	private bool EnableLabelColliders
	{
		set
		{
		}
	}

	private void Initialize()
	{
	}

	private void Awake()
	{
	}

	public void SetCollisions(bool willOpen)
	{
	}

	public void RemoveFromDisplayManagerWhileCarrying()
	{
	}

	public void AddBackToDisplayManagerAfterPlaced()
	{
	}

	public bool InstantInteract()
	{
		return false;
	}

	public bool HoldingInteract()
	{
		return false;
	}

	public bool RepairInteract(bool isHold)
	{
		return false;
	}

	public void StartPlacingMode()
	{
	}

	public void BoxUp()
	{
	}

	public void Place()
	{
	}

	public void Despawn()
	{
	}

	public void ResetDisplayData()
	{
	}

	public List<DisplaySlot> LabeledEmptySlots(int productID)
	{
		return null;
	}

	public bool CustomInteract()
	{
		return false;
	}
}
