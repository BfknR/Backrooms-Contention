using Firebase;
using Firebase.Analytics;
using UnityEngine;

public class AnalyticsService : MonoBehaviour, IAnalyticsService
{
    public static AnalyticsService Instance { get; private set; }

    public bool IsReady { get; private set; }

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            DependencyStatus status = task.Result;

            if(status == DependencyStatus.Available)
            {
                IsReady = true;
            }
            else
            {
                Debug.LogError($"Could not resolve all Firebase dependencies: {status}");
            }
        });
    }

    public void LogEvent(string eventName)
    {
        if(!IsReady) return;
        FirebaseAnalytics.LogEvent(eventName);
    }

    public void LogEvent(string eventName, string paramName, string paramValue)
    {
        if(!IsReady) return;
        FirebaseAnalytics.LogEvent(eventName, paramName, paramValue);
    }

    public void LogEvent(string eventName, string paramName, long paramValue)
    {
        if(!IsReady) return;
        FirebaseAnalytics.LogEvent(eventName, paramName, paramValue);
    }
}