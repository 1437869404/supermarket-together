using Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using XFrameEffect;

public class PcCamera : MonoBehaviour
{
	public CinemachineVirtualCamera virtualCamera;

	public XFrameManager xFrameManager;

	public Camera mainCamera;

	public Volume postVolume;

	public void OnCameraLive(ICinemachineCamera to, ICinemachineCamera from)
	{
	}
}
