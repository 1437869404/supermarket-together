using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using __Project__.Scripts.WallPaintSystem;

public class RackSlot : MonoBehaviour, IInteractable
{
	[SerializeField]
	private Highlightable m_Highlightable;

	[SerializeField]
	private Transform m_InteractionPosition;

	[SerializeField]
	private Label m_Label;

	private List<Box> m_Boxes;

	private List<PaintBucket> m_Buckets;

	private RackSlotData m_Data;

	private Tween m_ColliderEnabler;

	private Rack m_Rack;

	public bool Full => false;

	public int CurrentBoxID => 0;

	public RackSlotData Data
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public List<Box> Boxes => null;

	public Vector3 InteractionPosition => default;

	public Quaternion InteractionRotation => default;

	public bool HasBox => false;

	public bool HasLabel => false;

	public bool HasProduct => false;

	public int ProductCount => 0;

	public InteractactableType Type => InteractactableType.BOX;

	public bool ContinousInteraction => false;

	public InteractionType InteractionType => InteractionType.INSTANT;

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public string RepairInteractionHint => null;

	public bool NeedRepair { get; set; }

	public bool EnableBoxColliders
	{
		set
		{
		}
	}

	private void Start()
	{
	}

	private void Initialize()
	{
	}

	public bool IsBoxAlreadyExistInRack(int boxID, Box box)
	{
		return false;
	}

	public void AddBox(int boxID, Box box)
	{
	}

	public void RefreshLabel()
	{
	}

	public void AddBucket(int boxID, PaintBucket bucket)
	{
	}

	[ContextMenu("ReOrderBoxesPosition")]
	public void RePositionBoxes()
	{
	}

	public Box GetMinBoxInRack()
	{
		return null;
	}

	public Box TakeBoxFromRack()
	{
		return null;
	}

	public void RemoveFromRackManagerWhileCarrying()
	{
	}

	public void AddBackToRackManagerAfterPlaced()
	{
	}

	private void SetLabel()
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

	public bool CustomInteract()
	{
		return false;
	}

	public bool RepairInteract(bool isHold)
	{
		return false;
	}
}
