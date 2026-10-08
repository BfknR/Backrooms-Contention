using System;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

public class ConsentManager : MonoBehaviour
{
    public static ConsentManager Instance {get; private set; }

    public event Action OnConsentReady;

    // True once the consent flow has finished, whether or not it allows ads (declined, offline, or error).
    public bool IsConsentFlowFinished { get; private set; }

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RequestConsent()
    {
        ConsentRequestParameters request = new ConsentRequestParameters();

        ConsentInformation.Update(request, OnConsentInfoUpdated);
    }

    private void OnConsentInfoUpdated(FormError updateError)
    {
        if(updateError != null)
        {
            // handle error
            Debug.LogError($"Consent info update error: {updateError.Message}");
            IsConsentFlowFinished = true;
            NotifyIfAdsAllowed(); // previously stored consent may still allow ads
            return;
        }

        ConsentForm.LoadAndShowConsentFormIfRequired(OnConsentFormDismissed);
    }

    private void OnConsentFormDismissed(FormError formError)
    {
        IsConsentFlowFinished = true;
        NotifyIfAdsAllowed();
    }

    private void NotifyIfAdsAllowed()
    {
        if(ConsentInformation.CanRequestAds())
            OnConsentReady?.Invoke();
    }

    public bool CanRequestAds() => ConsentInformation.CanRequestAds();
}