using System;
using UnityEngine;

public class HapticsManager : MonoBehaviour
{
    const string hapticsPlayerPrefsKey = "hapticsActive";

    public bool IsEnabled { get; private set; } = true;

    public static HapticsManager Instance { get; private set; }

#if UNITY_ANDROID && !UNITY_EDITOR
    private AndroidJavaObject vibrator;
    private AndroidJavaClass vibrationEffectClass;
    private bool supportsAmplitudeControl;
#endif

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        IsEnabled = PlayerPrefs.GetInt(hapticsPlayerPrefsKey, 1) == 1;

#if UNITY_ANDROID && !UNITY_EDITOR
        InitializeAndroidVibrator();
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private void InitializeAndroidVibrator()
    {
        try
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");

                using (AndroidJavaClass buildVersion = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    int sdkInt = buildVersion.GetStatic<int>("SDK_INT");
                    supportsAmplitudeControl = sdkInt >= 26;
                }

                if(supportsAmplitudeControl)
                    vibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect");
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Haptics init failed: {e.Message}");
            vibrator = null;
        }
    }
#endif

    /// <summary> Vibrates for a duration in milliseconds, with instensity 1-255 (only applied on API 26+) </summary>
    private void Vibrate(long durationMs, int amplitude = 128)
    {
        if(!IsEnabled) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        if(vibrator == null) return;

        try
        {
            if (supportsAmplitudeControl)
            {
                AndroidJavaObject effect = vibrationEffectClass.CallStatic<AndroidJavaObject>(
                    "createOneShot", durationMs, amplitude);
                    vibrator.Call("vibrate", effect);
            }
            else
            {
                vibrator.Call("vibrate", durationMs);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Vibrate failed: {e.Message}");
        }
#endif
    }

    public void ToggleHaptics()
    {
        IsEnabled = !IsEnabled;
        PlayerPrefs.SetInt(hapticsPlayerPrefsKey, IsEnabled ? 1 : 0);

        if(IsEnabled) LightTap(); 
    }

    public void LightTap() => Vibrate(20, 80);
    public void MediumBuzz() => Vibrate(60, 160);
    public void StrongBuzz() => Vibrate(150, 255);
}