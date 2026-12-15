using UnityEngine;
using UnityEngine.UI;

public class SimpleFPSCounter : MonoBehaviour
{
	private GUIStyle fpsText;

	private float m_LastUpdateShowTime;

	private float m_UpdateShowDeltaTime;

	private int m_FrameUpdate;

	private float m_FPS;

	public Text fps;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
