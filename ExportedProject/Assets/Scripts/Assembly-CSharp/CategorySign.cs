using MyBox;
using TinyGiantStudio.Text;
using UnityEngine;
using __Project__.Scripts.Data;

public class CategorySign : MonoBehaviour, IInteractable
{
	[Separator("Placing Settings", false)]
	[SerializeField]
	private FurniturePlacingMode m_PlacingMode;

	[SerializeField]
	private int m_ID;

	[SerializeField]
	private Modular3DText m_SignFrontText;

	[SerializeField]
	private Modular3DText m_SignBackText;

	[SerializeField]
	private MeshRenderer m_NameBackgroundRenderer;

	[SerializeField]
	private MeshRenderer m_IconFrontRenderer;

	[SerializeField]
	private MeshRenderer m_IconBackRenderer;

	private CategorySignData m_CategorySignData;

	public InteractactableType Type => InteractactableType.BOX;

	public bool ContinousInteraction => false;

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public string RepairInteractionHint => null;

	public bool NeedRepair { get; set; }

	public FurniturePlacingMode PlacingMode => null;

	public InteractionType InteractionType => InteractionType.INSTANT;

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

	public CategorySignData Data
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Modular3DText SignFrontText
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Modular3DText SignBackText
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public MeshRenderer NameBackgroundRenderer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public MeshRenderer IconFrontRenderer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public MeshRenderer IconBackRenderer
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

	private void StartPlacingMode()
	{
	}

	public void PlaceCategorySign()
	{
	}

	public void Despawn()
	{
	}

	public bool CustomInteract()
	{
		return false;
	}
}
