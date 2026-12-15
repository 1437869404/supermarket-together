using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class PricingItem : MonoBehaviour
{
	[Header("Components")]
	[SerializeField]
	private Image m_ProductIconImage;

	[SerializeField]
	private TMP_Text m_ProductText;

	[SerializeField]
	private TMP_Text m_PreviousCostText;

	[SerializeField]
	private TMP_Text m_LastChangeDateText;

	[SerializeField]
	private TMP_Text m_CurrentCostText;

	[SerializeField]
	private TMP_Text m_AvgCostText;

	[SerializeField]
	private TMP_Text m_MarketPriceText;

	[SerializeField]
	private TMP_InputField m_PriceInput;

	[SerializeField]
	private TMP_Text m_PriceText;

	[SerializeField]
	private TMP_Text m_ProfitText;

	[SerializeField]
	private Color m_ProfitColor;

	[SerializeField]
	private Color m_LossColor;

	[SerializeField]
	private GameObject m_CurrentCostUpArrow;

	[SerializeField]
	private GameObject m_CurrentCostDownArrow;

	[SerializeField]
	private LocalizedString m_Today;

	[SerializeField]
	private LocalizedString m_DayBefore;

	[SerializeField]
	private LocalizedString m_AWhileAgo;

	private PricingProductViewer m_PricingProductViewer;

	private Pricing m_pricingData;

	public Pricing PricingData => null;

	public string ProductName => null;

	public string ProductBrand => null;

	public DisplayType StorageType => DisplayType.FREEZER;

	public ProductSO.ProductCategory ProductType => ProductSO.ProductCategory.EDIBLE;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnEnable()
	{
	}

	private void StartSetPrice(string input)
	{
	}

	private void OnDisable()
	{
	}

	public void Setup(Pricing data)
	{
	}

	public void SetPrice(string input)
	{
	}

	public string LastChangeDate(Pricing data)
	{
		return null;
	}

	public void UpdateLastChangeDate(Locale _ = null)
	{
	}

	private void UpdateProfit(float newPrice = -1f)
	{
	}

	public void SwitchCurrentCostArrow(bool isReset = false)
	{
	}

	public void GamepadInputFieldOpen()
	{
	}
}
