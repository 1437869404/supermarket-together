using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RechargeView : MonoBehaviour
{
	public static RechargeView Instance;

	public int[] awards;

	public float[] costs;

	public RectTransform topRect;

	public RectTransform btnRect;

	public Button noADBtn;

	public Button openBtn;

	public Button backBtn;

	public Button[] rechargeBtns;

	public TextMeshProUGUI[] awardTxts;

	public TextMeshProUGUI[] costTxts;

	private RectTransform rectTransform;

	private CanvasGroup canvasGroup;

	public void SetActive(bool isActive)
	{
	}

	private void Start()
	{
	}

	public void SetRechargeButton(int i)
	{
	}
}
