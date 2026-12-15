using UnityEngine;
using __Project__.Scripts.WallPaintSystem;

namespace __Project__.Scripts.Interaction
{
	public class BucketInteraction : global::Interaction
	{
		private PaintBucket m_Bucket;

		private int m_ColorIndex;

		private int m_PaintCount;

		private bool m_PlacingMode;

		[SerializeField]
		private float m_MaxRaycastDistance;

		[SerializeField]
		private LayerMask m_BucketInteractionLayer;

		private Camera m_MainCamera;

		private RaycastHit m_Hit;

		private Ray m_Ray;

		private RackSlot m_CurrentRackSlot;

		private TrashBin m_CurrentTrashBin;

		private PaintableWall m_CurrentWall;

		private bool m_HoldingUse;

		private float m_HoldingTime;

		private float m_HoldingInteractionTime;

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

		public void SetPaintCount(int count)
		{
		}

		public void CheckForInteraction()
		{
		}

		private void CheckHoldingInteraction()
		{
		}

		private void OnUse(bool down)
		{
		}

		private void OnDrop(bool down = false)
		{
		}

		private void OnBack()
		{
		}

		private void OnClose()
		{
		}

		private void DropBucket()
		{
		}

		private void ThrowIntoTrashBin()
		{
		}

		private void PaintWall()
		{
		}

		private void SetCurrentTrashBin(TrashBin trashBin)
		{
		}

		private void SetCurrentWall(PaintableWall wall)
		{
		}

		private void DefaultHints(bool show)
		{
		}

		private void PaintWallHints(bool show)
		{
		}

		private void PlacingModeHints(bool show)
		{
		}

		private void TrashBinHint(bool show)
		{
		}

		private void RackHints(bool show)
		{
		}
	}
}
