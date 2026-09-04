using System;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

public class ConsentManager : MonoBehaviour
{
    public static ConsentManager Instance {get; private set; }

    public event Action OnConsentReady;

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
            return;
        }

        ConsentForm.LoadAndShowConsentFormIfRequired(OnConsentFormDismissed);
    }

    private void OnConsentFormDismissed(FormError formError)
    {
        if(ConsentInformation.CanRequestAds())
            OnConsentReady?.Invoke();
    }

    public bool CanRequestAds() => ConsentInformation.CanRequestAds();
}