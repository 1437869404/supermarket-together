using TMPro;
using UnityEngine;

public class PriceTag : MonoBehaviour, IInteractable
{
	[SerializeField]
	private TMP_Text m_PriceText;

	private DisplaySlot m_DisplaySlot;

	public bool Enabled => false;

	public InteractactableType Type => InteractactableType.BOX;

	public bool ContinousInteraction => false;

	public DisplaySlot DisplaySlot => null;

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public string RepairInteractionHint => null;

	public bool NeedRepair { get; set; }

	public InteractionType InteractionType => InteractionType.INSTANT;

	public void EnableTag(DisplaySlot displaySlot)
	{
	}

	public void DisableTag()
	{
	}

	public void SetPrice(float price)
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

	public bool CustomInteract()
	{
		return false;
	}
}
