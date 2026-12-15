using Cinemachine;
using MyBox;
using UnityEngine;

public class CameraSettings : Singleton<CameraSettings>
{
	[SerializeField]
	private CinemachineVirtualCamera m_FPSCam;

	[SerializeField]
	private Camera m_uiCamera;

	[SerializeField]
	private Camera m_onboardingCamera;

	public void SetFOV(float fov)
	{
	}
}
