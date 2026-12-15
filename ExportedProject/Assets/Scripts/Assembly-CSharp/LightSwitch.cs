using UnityEngine;

public class LightSwitch : MonoBehaviour, IInteractable
{
	[SerializeField]
	private Animator m_Anim;

	[SerializeField]
	private string m_Section;

	public InteractactableType Type => InteractactableType.BOX;

	public bool ContinousInteraction => false;

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public string RepairInteractionHint => null;

	public bool NeedRepair { get; set; }

	public InteractionType InteractionType => InteractionType.INSTANT;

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
