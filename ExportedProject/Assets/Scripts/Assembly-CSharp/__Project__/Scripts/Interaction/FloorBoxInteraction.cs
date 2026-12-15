using UnityEngine;
using __Project__.Scripts.FloorPaintSystem;

namespace __Project__.Scripts.Interaction
{
	public class FloorBoxInteraction : global::Interaction
	{
		[SerializeField]
		private float m_MaxRaycastDistance;

		[SerializeField]
		private LayerMask m_FloorBoxInteractionLayer;

		[SerializeField]
		private float m_FloorPlacementInterval;

		[SerializeField]
		private float m_MinTimeToStartPlacingAfterOpeningBox;

		private FloorBox m_CurrentFloorBox;

		private PaintableFloor m_CurrentTargetFloor;

		private bool m_PlacingMode;

		private bool m_IsBoxOpen;

		private float m_LastPlaceTime;

		private TrashBin m_CurrentTrashBin;

		private Camera m_MainCamera;

		private RaycastHit m_Hit;

		private Ray m_Ray;

		private bool m_HoldingUse;

		private bool m_HoldingTake;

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

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void OnUse(bool down)
		{
		}

		private void OnTake(bool down)
		{
		}

		private void OnDrop(bool down = false)
		{
		}

		private void OnRotate(bool clockvise)
		{
		}

		private void OnBack()
		{
		}

		private void OnThrow()
		{
		}

		private void OnClose()
		{
		}

		private void CheckForInteraction()
		{
		}

		private void DropBox()
		{
		}

		private void SetCurrentFloor(PaintableFloor floor)
		{
		}

		private void PaintFloor()
		{
		}

		private void ThrowIntoTrashBin()
		{
		}

		private void SetCurrentTrashBin(TrashBin trashBin)
		{
		}

		private void DefaultHints(bool show)
		{
		}

		private void UpdateOpeningBoxHint()
		{
		}

		private void PlacingModeHints(bool show)
		{
		}

		private void TrashBinHint(bool show)
		{
		}

		private void FloorHints(bool show)
		{
		}
	}
}
