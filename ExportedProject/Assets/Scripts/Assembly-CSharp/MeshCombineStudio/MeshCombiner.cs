using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace MeshCombineStudio
{
	[ExecuteInEditMode]
	public class MeshCombiner : MonoBehaviour
	{
		public enum ObjectType
		{
			Normal = 0,
			LodGroup = 1,
			LodRenderer = 2
		}

		public enum HandleComponent
		{
			Disable = 0,
			Destroy = 1
		}

		public enum ObjectCenter
		{
			BoundsCenter = 0,
			TransformPosition = 1
		}

		public enum BackFaceTriangleMode
		{
			Box = 0,
			Direction = 1
		}

		public delegate void DefaultMethod();

		public enum RebakeLightingMode
		{
			CopyLightmapUvs = 0,
			RegenarateLightmapUvs = 1
		}

		[Serializable]
		public class SearchOptions
		{
			public enum ComponentCondition
			{
				And = 0,
				Or = 1,
				Not = 2
			}

			public enum LODGroupSearchMode
			{
				LodGroup = 0,
				LodRenderers = 1
			}

			public bool foldout;

			public GameObject parent;

			public ObjectCenter objectCenter;

			public LODGroupSearchMode lodGroupSearchMode;

			public bool useSearchBox;

			public Bounds searchBoxBounds;

			public bool searchBoxSquare;

			public Vector3 searchBoxPivot;

			public Vector3 searchBoxSize;

			public bool useMaxBoundsFactor;

			public float maxBoundsFactor;

			public bool useVertexInputLimit;

			public int vertexInputLimit;

			public bool useLayerMask;

			public LayerMask layerMask;

			public bool useTag;

			public string tag;

			public bool useNameContains;

			public List<string> nameContainList;

			public bool onlyActive;

			public bool onlyStatic;

			public bool onlyActiveMeshRenderers;

			public bool useComponentsFilter;

			public ComponentCondition componentCondition;

			public List<string> componentNameList;

			public SearchOptions(GameObject parent)
			{
			}

			public void GetSearchBoxBounds()
			{
			}
		}

		[Serializable]
		public class LODGroupSettings
		{
			public LODSettings[] lodSettings;

			public LODGroupSettings(int lodParentIndex)
			{
			}
		}

		[Serializable]
		public class LODSettings
		{
			public float screenRelativeTransitionHeight;

			public float fadeTransitionWidth;

			public LODSettings(float screenRelativeTransitionHeight)
			{
			}
		}

		public class LodParentHolder
		{
			public GameObject go;

			public Transform t;

			public bool found;

			public int[] lods;

			public LodParentHolder(int lodCount)
			{
			}

			public void Create(MeshCombiner meshCombiner, int lodParentIndex)
			{
			}

			public void Reset()
			{
			}
		}

		public static List<MeshCombiner> instances;

		[CompilerGenerated]
		private DefaultMethod m_OnCombiningReady;

		public MeshCombineJobManager.JobSettings jobSettings;

		public LODGroupSettings[] lodGroupsSettings;

		public ComputeShader computeDepthToArray;

		public GameObject instantiatePrefab;

		public const int maxLodCount = 8;

		public string saveMeshesFolder;

		public ObjectOctree.Cell octree;

		public List<ObjectOctree.MaxCell> changedCells;

		[NonSerialized]
		public bool octreeContainsObjects;

		public bool unitySettingsFoldout;

		public SearchOptions searchOptions;

		public CombineConditionSettings combineConditionSettings;

		public bool outputSettingsFoldout;

		public bool useCells;

		public int cellSize;

		public Vector3 cellOffset;

		public bool useVertexOutputLimit;

		public int vertexOutputLimit;

		public RebakeLightingMode rebakeLightingMode;

		public bool copyBakedLighting;

		public bool validCopyBakedLighting;

		public bool rebakeLighting;

		public bool validRebakeLighting;

		public float scaleInLightmap;

		public bool addMeshColliders;

		public bool addMeshCollidersInRange;

		public Bounds addMeshCollidersBounds;

		public bool makeMeshesUnreadable;

		public bool removeTrianglesBelowSurface;

		public bool noColliders;

		public LayerMask surfaceLayerMask;

		public float maxSurfaceHeight;

		public bool removeOverlappingTriangles;

		public bool removeSamePositionTriangles;

		public GameObject overlappingCollidersGO;

		public LayerMask overlapLayerMask;

		public int voxelizeLayer;

		public int lodGroupLayer;

		public bool removeBackFaceTriangles;

		public BackFaceTriangleMode backFaceTriangleMode;

		public Vector3 backFaceDirection;

		public Bounds backFaceBounds;

		public bool twoSidedShadows;

		public bool weldVertices;

		public bool weldSnapVertices;

		public float weldSnapSize;

		public bool weldIncludeNormals;

		public bool jobSettingsFoldout;

		public bool runtimeSettingsFoldout;

		public bool combineInRuntime;

		public bool combineOnStart;

		public bool useCombineSwapKey;

		public KeyCode combineSwapKey;

		public HandleComponent originalMeshRenderers;

		public HandleComponent originalLODGroups;

		public Vector3 oldPosition;

		public Vector3 oldScale;

		public LodParentHolder[] lodParentHolders;

		[HideInInspector]
		public List<CachedGameObject> foundObjects;

		[HideInInspector]
		public List<CachedLodGameObject> foundLodObjects;

		[HideInInspector]
		public List<LODGroup> foundLodGroups;

		[HideInInspector]
		public List<Collider> foundColliders;

		public HashSet<LODGroup> uniqueFoundLodGroups;

		public HashSet<Mesh> unreadableMeshes;

		public HashSet<Mesh> selectImportSettingsMeshes;

		public FoundCombineConditions foundCombineConditions;

		public HashSet<MeshCombineJobManager.MeshCombineJob> meshCombineJobs;

		public int totalMeshCombineJobs;

		public int mrDisabledCount;

		public bool combined;

		public bool activeOriginal;

		public bool combinedActive;

		public bool drawGizmos;

		public bool drawMeshBounds;

		public int originalTotalVertices;

		public int originalTotalTriangles;

		public int totalVertices;

		public int totalTriangles;

		public int originalDrawCalls;

		public int newDrawCalls;

		public float combineTime;

		public FastList<MeshColliderAdd> addMeshCollidersList;

		private HashSet<Transform> uniqueLodObjects;

		[NonSerialized]
		private MeshCombiner thisInstance;

		private bool hasFoundFirstObject;

		private Bounds bounds;

		private Stopwatch stopwatch;

		public event DefaultMethod OnCombiningReady
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void AddMeshColliders()
		{
		}

		public void ExecuteOnCombiningReady()
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public static MeshCombiner GetInstance(string name)
		{
			return null;
		}

		public void CopyJobSettingsToAllInstances()
		{
		}

		public void InitMeshCombineJobManager()
		{
		}

		public void CreateLodGroupsSettings()
		{
		}

		private void StartRuntime()
		{
		}

		public void DestroyCombinedObjects()
		{
		}

		private void Reset()
		{
		}

		public void AbortAndClearMeshCombineJobs()
		{
		}

		public void ClearMeshCombineJobs()
		{
		}

		public void AddObjects(List<Transform> transforms, bool useSearchOptions, bool checkForLODGroups = true)
		{
		}

		public void AddObjectsAutomatically()
		{
		}

		public void AddFoundObjectsToOctree()
		{
		}

		public void ResetOctree()
		{
		}

		public void CalcOctreeSize(Bounds bounds)
		{
		}

		public void ApplyChanges()
		{
		}

		public void CombineAll()
		{
		}

		private void InitAndResetLodParentsCount()
		{
		}

		public void AddObjectsFromSearchParent()
		{
		}

		private void AddLodGroups(LODGroup[] lodGroups, bool useSearchOptions = true)
		{
		}

		private void AddTransforms(Transform[] transforms, bool useSearchOptions = true)
		{
		}

		private int ValidObject(Transform t, ObjectType objectType, bool useSearchOptions, ref CachedGameObject cachedGameObject)
		{
			return 0;
		}

		public void RestoreOriginalRenderersAndLODGroups()
		{
		}

		public void SwapCombine()
		{
		}

		private void SetOriginalCollidersActive(bool active)
		{
		}

		public void ExecuteHandleObjects(bool active, HandleComponent handleOriginalObjects, HandleComponent handleOriginalLodGroups, bool includeColliders = true)
		{
		}

		private void DrawGizmosCube(Bounds bounds, Color color)
		{
		}

		private void OnDrawGizmosSelected()
		{
		}

		private void LogOctreeInfo()
		{
		}
	}
}
