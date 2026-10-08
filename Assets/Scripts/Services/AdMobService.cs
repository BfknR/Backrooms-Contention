using System.Collections;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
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
    private const float MaxRetryDelay = 60f;

    private bool isInitialized;
    private bool isInitializing;
    private bool isLoadingInterstitial;
    private bool bannerWanted;
    private bool bannerLoaded;
    private int lossCount;
    private int interstitialRetryAttempt;
    private int bannerRetryAttempt;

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

    // Subscribed in Start (not OnEnable) so every Awake has run and ConsentManager.Instance is set.
    private void Start()
    {
        if(Instance != this) return;

        ConsentManager.Instance.OnConsentReady += Initialize;

        // Consent stored from a previous session already allows ads, even if refreshing it fails (e.g. offline).
        if(ConsentManager.Instance.CanRequestAds()) Initialize();
    }

    private void OnDestroy()
    {
        if(Instance != this) return;

        if(ConsentManager.Instance != null) ConsentManager.Instance.OnConsentReady -= Initialize;
        interstitialAd?.Destroy();
        bannerView?.Destroy();
    }

    private void Initialize()
    {
        if(isInitialized || isInitializing) return;

        isInitializing = true;
        MobileAds.Initialize(initStatus =>
        {
            isInitializing = false;
            isInitialized = true;
            LoadInterstitial();
            EnsureBanner();
        });
    }

    private void LoadInterstitial()
    {
        if(!isInitialized || isLoadingInterstitial || interstitialAd != null) return;
        if(!ConsentManager.Instance.CanRequestAds()) return;

        isLoadingInterstitial = true;
        AdRequest request = new AdRequest();
        InterstitialAd.Load(adConfig.interstitialAdUnitId, request, (ad, error) =>
        {
            isLoadingInterstitial = false;

            if(error != null || ad == null)
            {
                RetryInterstitialLoad();
                return;
            }

            interstitialRetryAttempt = 0;
            interstitialAd = ad;
            interstitialAd.OnAdFullScreenContentClosed += HandleInterstitialFinished;
            interstitialAd.OnAdFullScreenContentFailed += _ => HandleInterstitialFinished();
        });
    }

    private void HandleInterstitialFinished()
    {
        interstitialAd?.Destroy();
        interstitialAd = null;
        LoadInterstitial();
    }

    private void RetryInterstitialLoad()
    {
        float delay = Mathf.Min(Mathf.Pow(2f, interstitialRetryAttempt), MaxRetryDelay);
        interstitialRetryAttempt++;
        StartCoroutine(RetryInterstitialLoadAfter(delay));
    }

    private IEnumerator RetryInterstitialLoadAfter(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        LoadInterstitial();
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

        // Only reset once an ad is really shown, so an ad that wasn't ready is shown on the next loss instead.
        if(interstitialAd != null && interstitialAd.CanShowAd())
        {
            lossCount = 0;
            PlayerPrefs.SetInt(LossCountKey, lossCount);
            interstitialAd.Show();
            AnalyticsService.Instance.LogEvent("ad_shown");
        }
        else
        {
            PlayerPrefs.SetInt(LossCountKey, lossCount);
            LoadInterstitial();
        }
    }
    // True once the banner has loaded, or can never load (ads removed or consent denied), so loading screens can wait on it.
    public bool IsBannerReady => bannerLoaded
        || RemoveAdsPurchaseHandler.AreAdsRemoved
        || (ConsentManager.Instance.IsConsentFlowFinished && !ConsentManager.Instance.CanRequestAds());

    public void ShowBanner()
    {
        bannerWanted = true;

        if(RemoveAdsPurchaseHandler.AreAdsRemoved) return;

        EnsureBanner();
        bannerView?.Show();
    }

    // Creates and loads the banner once, hidden until ShowBanner() is called. An existing banner refreshes itself.
    private void EnsureBanner()
    {
        if(bannerView != null) return;
        if(RemoveAdsPurchaseHandler.AreAdsRemoved) return;
        if(!isInitialized || !ConsentManager.Instance.CanRequestAds()) return;

        AdSize adaptativeSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
        bannerView = new BannerView(adConfig.bannerAdUnitID, adaptativeSize, AdPosition.Bottom);
        bannerView.OnBannerAdLoaded += () =>
        {
            bannerLoaded = true;
            bannerRetryAttempt = 0;
            if(!bannerWanted) bannerView?.Hide();
        };
        // Drop a banner that failed to load and retry with backoff.
        bannerView.OnBannerAdLoadFailed += error =>
        {
            Debug.LogWarning($"Banner load failed: {error.GetMessage()}");
            bannerLoaded = false;
            bannerView?.Destroy();
            bannerView = null;

            float delay = Mathf.Min(Mathf.Pow(2f, bannerRetryAttempt), MaxRetryDelay);
            bannerRetryAttempt++;
            StartCoroutine(RetryBannerAfter(delay));
        };

        if(!bannerWanted) bannerView.Hide();
        bannerView.LoadAd(new AdRequest());
    }

    private IEnumerator RetryBannerAfter(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        EnsureBanner();
        if(bannerWanted) bannerView?.Show();
    }

    public void HideBanner()
    {
        bannerWanted = false;
        bannerView?.Hide();
    }
}
