using System.Collections.Generic;
using UnityEngine;

public class Mop : MonoBehaviour, IInteractable
{
	public InteractactableType Type => InteractactableType.BOX;

	public bool ContinousInteraction => false;

	public List<Renderer> Renderers => null;

	public string InteractionHint => null;

	public InteractionType InteractionType => InteractionType.INSTANT;

	public string InstantInteractionHint => null;

	public string HoldingInteractionHint => null;

	public string SecondInteractionHint => null;

	public bool NeedRepair
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string RepairInteractionHint => null;

	public bool CustomInteract()
	{
		return false;
	}

	public bool HoldingInteract()
	{
		return false;
	}

	public bool InstantInteract()
	{
		return false;
	}

	public bool Interact()
	{
		return false;
	}

	public bool RepairInteract(bool isHold)
	{
		return false;
	}
}
