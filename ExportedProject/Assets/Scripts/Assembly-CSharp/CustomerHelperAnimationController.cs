using UnityEngine;
using UnityEngine.AI;

public class CustomerHelperAnimationController : MonoBehaviour
{
	[SerializeField]
	private NavMeshAgent m_Agent;

	[SerializeField]
	private Animator m_Animator;

	private float m_AnimationWalkingSpeed;

	private void Update()
	{
	}

	public void SetAnimationSpeed(float speed)
	{
	}
}
