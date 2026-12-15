using System.Collections.Generic;
using MyBox;
using UnityEngine;

public class Box : MonoBehaviour, IInteractable
{
	private const float m_ClosingBoxTime = 0.7f;

	private const float m_AnimationTransitionTime = 0.7f;

	[Separator("Components", false)]
	[SerializeField]
	private int m_ID;

	[SerializeField]
	private MeshRenderer m_ProductIconImage;

	[SerializeField]
	private GameObject m_IconUI;

	[SerializeField]
	private Animation m_Animation;

	[SerializeField]
	private Transform m_ProductsParent;

	[SerializeField]
	private BoxSO m_BoxSO;

	[SerializeField]
	private Renderer[] m_RenderersToHighlight;

	private List<Product> m_Products;

	private BoxData m_Data;

	private bool m_SpawnedProducts;

	private bool m_InAnimationTransition;

	private bool m_Racked;

	[SerializeField]
	private bool m_IsBoxOccupied;

	private Transform m_OccupyOwner;

	private BoxPlacingMode m_BoxPlacingMode;

	private Rigidbody m_RigidBody;

	public BoxSize Size => BoxSize._8x8x8;

	public InteractactableType Type => InteractactableType.BOX;

	public bool IsOpen => false;

	public bool InAnimationTransition => false;

	public bool ContinousInteraction => false;

	public ProductSO Product => null;

	public bool Full => false;

	public int MaxProductCount => 0;

	public BoxData Data
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public string RepairInteractionHint => null;

	public bool NeedRepair { get; set; }

	public InteractionType InteractionType => InteractionType.INSTANT;

	public int BoxID => 0;

	public bool Racked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool HasProducts => false;

	public Renderer[] RenderersToHighlight => null;

	public bool IsBoxOccupied => false;

	public int ProductCount => 0;

	public Transform OccupyOwner => null;

	public Rigidbody RigidBody => null;

	private void Initialize()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	public void Setup(int productID, bool newBox = false)
	{
	}

	public void SetOccupy(bool isOccupy, Transform occupyOwner)
	{
	}

	public void OpenBox()
	{
	}

	public void CloseBox(bool force = false)
	{
	}

	public void FrezeeBox()
	{
	}

	public void PickUp()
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

	public Product GetProductFromBox()
	{
		return null;
	}

	public void AddProduct(int productID, Product item)
	{
	}

	public void AddProductData(int productID, int count, out int addedProductCount)
	{
		addedProductCount = default;
	}

	public void AddProductOnlyAnimate(int productID, Product item, int productIndex)
	{
	}

	public void ResetBox()
	{
	}

	public void DropBox()
	{
	}

	private void SpawnProducts(bool loadFromData = false)
	{
	}

	private void DespawnProducts()
	{
	}

	private void SetIdle()
	{
	}

	private void SetInAnimationTransition()
	{
	}

	public bool CustomInteract()
	{
		return false;
	}
}
