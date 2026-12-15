using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Label : MonoBehaviour, IInteractable
{
	[SerializeField]
	private Image m_ProductIconImage;

	[SerializeField]
	private MeshRenderer m_ProductIconMeshRenderer;

	[SerializeField]
	private TMP_Text m_ProductCount;

	private DisplaySlot m_DisplaySlot;

	private RackSlot m_RackSlot;

	public bool Enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int ProductCount
	{
		set
		{
		}
	}

	public DisplaySlot DisplaySlot => null;

	public RackSlot RackSlot => null;

	public InteractactableType Type => InteractactableType.BOX;

	public bool ContinousInteraction => false;

	public InteractionType InteractionType => InteractionType.INSTANT;

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public string RepairInteractionHint => null;

	public bool NeedRepair { get; set; }

	public void DisplaySetup(DisplaySlot displaySlot)
	{
	}

	public void RackSetup(RackSlot rackSlot)
	{
	}

	public void DisableTag()
	{
	}

	public void SetProductIcon(int productID)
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

	private void ClearLabel()
	{
	}

	public bool CustomInteract()
	{
		return false;
	}
}
