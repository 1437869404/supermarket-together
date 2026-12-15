using System.Collections.Generic;
using UnityEngine;

public class SortableBox : MonoBehaviour
{
	public bool IsPlaced;

	public Vector3 StartPos;

	public Vector3Int Size;

	public List<BoxCell> cells;

	public float BoxVolume;

	private Rigidbody m_BoxRigidbody;

	public Rigidbody BoxRigidbody => null;

	private void Start()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}

	[ContextMenu("CreateCells")]
	private void CreateCells()
	{
	}
}
