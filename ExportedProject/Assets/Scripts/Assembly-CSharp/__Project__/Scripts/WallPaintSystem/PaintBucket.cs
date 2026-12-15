using UnityEngine;

namespace __Project__.Scripts.WallPaintSystem
{
	public class PaintBucket : MonoBehaviour, IInteractable
	{
		[HideInInspector]
		public int colorIndex;

		[HideInInspector]
		public BucketData bucketData;

		public Vector3 positionOffset;

		[HideInInspector]
		public bool isAlreadySpawned;

		[HideInInspector]
		public int paintCount;

		[SerializeField]
		private int m_MaxPaintCount;

		[SerializeField]
		private Transform m_PivotRef;

		[SerializeField]
		private GameObject m_PaintObject;

		private MeshRenderer m_ObjectRenderer;

		public int bucketID;

		[SerializeField]
		public Renderer[] renderersToHighlight;

		public BucketPlacingMode placingMode;

		public bool isHolding;

		[SerializeField]
		private Wobble wobble;

		public InteractactableType Type => InteractactableType.BOX;

		public bool ContinousInteraction => false;

		public InteractionType InteractionType => InteractionType.INSTANT;

		public string InstantInteractionHint => null;

		public string HoldingInteractionHint => null;

		public string SecondInteractionHint => null;

		public string RepairInteractionHint => null;

		public bool NeedRepair { get; set; }

		public bool InAnimationTransition { get; set; }

		public void Initialize(bool isRacked, BucketData data)
		{
		}

		private float GetPaintRatio(int offset)
		{
			return 0f;
		}

		public void PaintWall()
		{
		}

		private void TweenMaterial(float target)
		{
		}

		private void BucketFinished()
		{
		}

		public void GrabThis()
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

		public void PaintFinished()
		{
		}

		public void Despawn()
		{
		}

		private void Update()
		{
		}

		public void StopWobble()
		{
		}
	}
}
