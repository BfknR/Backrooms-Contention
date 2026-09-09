using UnityEngine;

public class RemoveAdsPurchaseHandler : MonoBehaviour
{
    [SerializeField] private GameObject removeAdsButton;

    private const string RemoveAdsProductId = "remove_ads";
    private const string AdsRemovedKey = "AdsRemoved";

    public static bool AreAdsRemoved {get; private set;}

    private void Awake()
    {
        AreAdsRemoved = PlayerPrefs.GetInt(AdsRemovedKey, 0) == 1;
        UpdateButtonVisibility();
    }

    private void OnEnable()
    {
        IAPManager.Instance.OnProductPurchased += HandleProductPurchased;
    }

    private void OnDisable()
    {
        IAPManager.Instance.OnProductPurchased -= HandleProductPurchased;
    }

    private void HandleProductPurchased(string productId)
    {
        if(productId != RemoveAdsProductId || AreAdsRemoved) return;

        AreAdsRemoved = true;
        PlayerPrefs.SetInt(AdsRemovedKey, 1);
        AnalyticsService.Instance.LogEvent("iap_purchase", "product", RemoveAdsProductId);
        UpdateButtonVisibility();
    }

    private void UpdateButtonVisibility()
    {
        removeAdsButton.SetActive(!AreAdsRemoved);
    }

    public void PurchaseRemoveAds()
    {
        IAPManager.Instance.Purchase(RemoveAdsProductId);
    }
}