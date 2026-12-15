using System;
using System.Collections.Generic;
using MyBox;
using UnityEngine;
using __Project__.Scripts.FloorPaintSystem;
using __Project__.Scripts.WallPaintSystem;

namespace __Project__.Scripts.Managers
{
	public class PaintManager : Singleton<PaintManager>
	{
		public PaintBucket selectedBucket;

		public FloorBox selectedFloorBox;

		public List<ColorData> wallColorDataList;

		public List<ColorData> bucketColorDataList;

		public List<ColorData> shelfColorDataList;

		public List<FloorTextureData> floorTextureDataList;

		private List<PaintBucket> m_BucketList;

		private List<FloorBox> m_FloorBoxes;

		public List<PaintableWall> walls;

		public List<PaintableFloor> floors;

		public bool isFloorPaintingStarted;

		[SerializeField]
		private Vector3 m_targetScaleForFloorAnimation;

		public Action onWallPainted;

		public bool IsPaintLeft => false;

		private void Start()
		{
		}

		public void StartPainting(PaintableWall wall)
		{
		}

		private void SwitchMaterialData(MeshRenderer wallRenderer, Material material, int index)
		{
		}

		public ColorData GetColorDataFromList(int colorIndex)
		{
			return default;
		}

		public ColorData GetColorDataFromList(int colorIndex, bool isBucket)
		{
			return default;
		}

		public FloorTextureData GetTextureDataFromList(FloorTextureType type)
		{
			return null;
		}

		public void GrabPaintBucket(PaintBucket bucket)
		{
		}

		private void ReleasePaintBucket()
		{
		}

		public void RemoveBucket(PaintBucket paintBucket)
		{
		}

		public void AddBucket(PaintBucket paintBucket)
		{
		}

		public void AddFloorBox(FloorBox floorBox)
		{
		}

		public void RemoveFloorBox(FloorBox floorBox)
		{
		}

		private void SetBucketSaveData()
		{
		}

		private void LoadBucketData()
		{
		}

		private void SetFloorBoxSaveData()
		{
		}

		private void LoadFloorBoxData()
		{
		}

		private void LoadWallPaintData()
		{
		}

		private void LoadFloorPaintData()
		{
		}

		private void SaveWallPaintData()
		{
		}

		private void SaveFloorData()
		{
		}

		[Tooltip("Use only for editor. sets all paintable walls")]
		public void SetAllPaintableWalls()
		{
		}

		[Tooltip("Use only for editor. sets all paintable floors")]
		public void SetAllPaintableFloors()
		{
		}

		public void ReplaceFloor(PaintableFloor targetFloor)
		{
		}

		public void GrabFloorBox(FloorBox floorBox)
		{
		}
	}
}
