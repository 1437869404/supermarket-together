using UnityEngine;
using UnityEngine.AI;

public class CashierAnimationController : MonoBehaviour
{
	[SerializeField]
	private NavMeshAgent m_Agent;

	[SerializeField]
	private Animator m_Animator;

	public bool Carrying
	{
		set
		{
		}
	}

	private void Update()
	{
	}

	public void SetAnimationSpeed(float speed)
	{
	}
}
