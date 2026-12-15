using UnityEngine;
using UnityEngine.Purchasing;

public class MyIAPManager : MonoBehaviour, IStoreListener
{
	public static MyIAPManager Instance;

	private IStoreController m_StoreController;

	private IExtensionProvider m_StoreExtensionProvider;

	private bool m_PurchaseInProgress;

	private IAppleExtensions m_AppleExtensions;

	public const string C_ITEM_0 = "supermarketsim_noads";

	public const string C_ITEM_1 = "supermarketsim_little1000";

	public const string C_ITEM_2 = "supermarketsim_small";

	public const string C_ITEM_3 = "supermarketsim_middle";

	public const string C_ITEM_4 = "supermarketsim_large";

	public const string C_ITEM_5 = "supermarketsim_restocker";

	public const string C_ITEM_6 = "supermarketsim_music";

	public const string C_ITEM_7 = "supermarketsim_selfcheckout";

	public const string C_ITEM_8 = "supermarketsim_enterence";

	public const string C_ITEM_9 = "supermarketsim_paintsfloor";

	private void Awake()
	{
	}

	public void Init()
	{
	}

	public void InitUnityPurchase()
	{
	}

	private bool IsInitialized()
	{
		return false;
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
	}

	public void OnInitializeFailed(InitializationFailureReason error, string message)
	{
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(UnityEngine.Purchasing.Product item, PurchaseFailureReason r)
	{
	}

	private void OnTransactionsRestored(bool success)
	{
	}

	private void OnDeferred(UnityEngine.Purchasing.Product item)
	{
	}

	public void BuyProductByID(string productId)
	{
	}

	public void DoConfirmPendingPurchaseByID(string productId)
	{
	}

	public void RestorePurchases()
	{
	}

	private void IAPDebugLogError(string arg)
	{
	}

	private void IAPDebugLog(string arg)
	{
	}
}
