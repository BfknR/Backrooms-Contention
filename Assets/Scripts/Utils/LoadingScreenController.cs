using System;
using System.Collections;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenController : MonoBehaviour
{
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Image blackOverlay;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image progressBarFill;
    [SerializeField] private SkeletonGraphic patientAnimation;
    [SerializeField] private string idleAnimationname = "Idle";
    [SerializeField] private float minimumLoadDuration = 3f;
    [SerializeField] private float fadeInDuration = 0.4f;
    [SerializeField] private float bannerWaitTimeout = 8f;

    public event Action OnLoadingComplete;

    public void StartLoading()
    {
        loadingPanel.SetActive(true);
        SetOverlayAlpha(1f);
        patientAnimation.AnimationState.SetAnimation(0, idleAnimationname, true);
        StartCoroutine(LoadSequence());
    }

    private IEnumerator LoadSequence()
    {
        yield return FadeOverlay(1f, 0f, fadeInDuration);
        float elapsed = 0f;

        while(elapsed < minimumLoadDuration)
        {
            elapsed += Time.deltaTime;
            progressBarFill.fillAmount = Mathf.Clamp01(elapsed / minimumLoadDuration) * 0.9f;
            yield return null;
        }

        progressBarFill.fillAmount = 0.9f;

        while(!AllServicesReady()) yield return null;

        // Hold the loading screen until the banner is ready, but never block the game on a slow or failing ad request.
        float bannerWait = 0f;
        while(!AdMobService.Instance.IsBannerReady && bannerWait < bannerWaitTimeout)
        {
            bannerWait += Time.deltaTime;
            yield return null;
        }

        progressBarFill.fillAmount = 1f;
        yield return new WaitForSeconds(0.15f);

        loadingPanel.SetActive(false);
        OnLoadingComplete?.Invoke();
    }

    private IEnumerator FadeOverlay(float from, float to, float duration)
    {
        float elapsed = 0f;

        while(elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            SetOverlayAlpha(Mathf.Lerp(from, to, elapsed / duration));
            yield return null;
        }

        SetOverlayAlpha(to);
    }

    private void SetOverlayAlpha(float alpha)
    {
        Color c = blackOverlay.color;
        c.a = alpha;
        blackOverlay.color = c;
    }

    private bool AllServicesReady()
    {
        return ConsentManager.Instance.IsConsentFlowFinished
            && AnalyticsService.Instance.IsReady;
    }
}