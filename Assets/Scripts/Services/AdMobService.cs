using GoogleMobileAds.Api;
using UnityEngine;

public interface IAdsService
{
    void ShowInterstitial();
    void ShowBanner();
    void HideBanner();
}

public class AdMobService : MonoBehaviour, IAdsService
{
    private const string LossCountKey = "InterstitialLossCount";

    public static AdMobService Instance { get; private set; }

    [SerializeField] private AdConfig adConfig;
    [SerializeField] private int showAdEveryNLosses = 3;

    private InterstitialAd interstitialAd;
    private BannerView bannerView;
    private bool isInitialized;
    private int lossCount;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        lossCount = PlayerPrefs.GetInt(LossCountKey, 0);
    }

    private void OnEnable()
    {
        ConsentManager.Instance.OnConsentReady += Initialize;
    }

    private void OnDisable()
    {
        ConsentManager.Instance.OnConsentReady -= Initialize;
    }

    private void Initialize()
    {
        if(isInitialized) return;

        MobileAds.Initialize(initStatus =>
        {
            isInitialized = true;
            LoadInterstitial();
        });
    }

    private void LoadInterstitial()
    {
        if(!ConsentManager.Instance.CanRequestAds()) return;

        AdRequest request = new AdRequest();
        InterstitialAd.Load(adConfig.interstitialAdUnitId, request, (ad, error) =>
        {
            if(error != null || ad == null) return;

            interstitialAd = ad;
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                interstitialAd = null;
                LoadInterstitial();
            };
        });
    }

    public void ShowInterstitial()
    {
        if(RemoveAdsPurchaseHandler.AreAdsRemoved) return;

        lossCount++;

        if(lossCount < showAdEveryNLosses)
        {
            PlayerPrefs.SetInt(LossCountKey, lossCount);
            return;   
        }

        lossCount = 0;
        PlayerPrefs.SetInt(LossCountKey, lossCount);

        if(interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
            AnalyticsService.Instance.LogEvent("ad_shown");
        }
    }
    public void ShowBanner()
    {
        if(RemoveAdsPurchaseHandler.AreAdsRemoved) return;
        if(!ConsentManager.Instance.CanRequestAds()) return;

        if(bannerView == null)
        {
            AdSize adaptativeSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);            
            bannerView = new BannerView(adConfig.bannerAdUnitID, adaptativeSize, AdPosition.Bottom);
        }

        AdRequest request = new AdRequest();
        bannerView.LoadAd(request);
        bannerView.Show();
    }
    public void HideBanner()
    {
        bannerView?.Hide();
    }
}