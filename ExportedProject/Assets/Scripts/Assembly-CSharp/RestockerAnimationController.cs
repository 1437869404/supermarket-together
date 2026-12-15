using UnityEngine;
using UnityEngine.AI;

public class RestockerAnimationController : MonoBehaviour
{
	[SerializeField]
	private NavMeshAgent m_Agent;

	[SerializeField]
	private Animator m_Animator;

	private float m_AnimationWalkingSpeed;

	public bool Carrying
	{
		set
		{
		}
	}

	private void Update()
	{
	}
}
