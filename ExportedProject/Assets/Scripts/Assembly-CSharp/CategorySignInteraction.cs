public class CategorySignInteraction : Interaction
{
	public static CategorySignInteraction Instance;

	private CategorySign m_CategorySign;

	private bool m_PlacingMode;

	public override IInteractable Interactable
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override bool Enable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool PlacingMode
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnUse(bool down)
	{
	}

	private void OnCancel()
	{
	}

	private void OnRotate(bool clockvise)
	{
	}

	private void OnClose()
	{
	}

	private void PlaceCategorySign()
	{
	}

	public void CloseCategoryMenu()
	{
	}

	public void MovingHints(bool show)
	{
	}
}
