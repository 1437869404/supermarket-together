using UnityEngine;

public class ScannerInteraction : Interaction
{
	[SerializeField]
	private ScannerDevice m_ScannerDevice;

	[SerializeField]
	private TabletDevice m_TabletDevice;

	[SerializeField]
	private float m_MaxRaycastDistance;

	[SerializeField]
	private LayerMask m_LabelInteractionLayer;

	private Camera m_MainCamera;

	private RaycastHit m_Hit;

	private Ray m_Ray;

	private IInteractable m_CurrentInteractable;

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

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnBack()
	{
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void CheckForInteraction()
	{
	}

	private void SetCurrentInteractable(IInteractable label)
	{
	}

	public void EnableDevice()
	{
	}

	public void DisableDevice()
	{
	}
}
