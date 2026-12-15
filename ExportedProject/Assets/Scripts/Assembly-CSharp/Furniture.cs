using MyBox;
using UnityEngine;

public class Furniture : MonoBehaviour, IInteractable
{
	[Separator("Placing Settings", false)]
	[SerializeField]
	private FurniturePlacingMode m_PlacingMode;

	[SerializeField]
	private InteriorSpotLight m_InteriorSpotLight;

	[SerializeField]
	private Speaker m_speaker;

	[SerializeField]
	private int m_ID;

	private FurnitureData m_Data;

	public InteractactableType Type => InteractactableType.BOX;

	public bool ContinousInteraction => false;

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public string RepairInteractionHint => null;

	public bool NeedRepair { get; set; }

	public FurniturePlacingMode PlacingMode => null;

	public InteractionType InteractionType => InteractionType.INSTANT;

	public InteriorSpotLight InteriorSpotLight
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Speaker Speaker
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int ID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public FurnitureData Data
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	private void FixedUpdate()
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

	public void Despawn()
	{
	}

	public bool CustomInteract()
	{
		return false;
	}
}
