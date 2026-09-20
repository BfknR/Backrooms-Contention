using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Asks for an App Store / Google Play rating through the native in-app prompt.
/// Call TryPrompt on game over: it counts the game and only fires when every gate passes.
/// Android needs the Google Play In-App Review Unity plugin plus the GOOGLE_PLAY_REVIEW scripting define,
/// otherwise the Android request is skipped.
/// </summary>
public class ReviewPrompter : MonoBehaviour
{
    private const string FirstLaunchKey = "ReviewFirstLaunchTicks";
    private const string GamesPlayedKey = "ReviewGamesPlayed";
    private const string LastPromptTicksKey = "ReviewLastPromptTicks";
    private const string LastPromptVersionKey = "ReviewLastPromptVersion";

    public static ReviewPrompter Instance { get; private set; }

    [SerializeField] private int minGamesPlayed = 5;
    [SerializeField] private int minDaysSinceInstall = 3;
    [Tooltip("Apple caps the prompt at 3 per year, so keep this above ~90 to avoid burning the quota.")]
    [SerializeField] private int minDaysBetweenPrompts = 90;

    private int gamesPlayed;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        gamesPlayed = PlayerPrefs.GetInt(GamesPlayedKey, 0);

        if(!PlayerPrefs.HasKey(FirstLaunchKey))
            PlayerPrefs.SetString(FirstLaunchKey, DateTime.UtcNow.Ticks.ToString());
    }

    /// <summary>
    /// Counts one finished game and requests a review if the player is engaged enough.
    /// Only pass isPositiveMoment = true when the run went well (e.g. new high score); never after a bad one.
    /// Don't wire this to a button: the OS may silently decline to show the prompt.
    /// </summary>
    public void TryPrompt(bool isPositiveMoment)
    {
        gamesPlayed++;
        PlayerPrefs.SetInt(GamesPlayedKey, gamesPlayed);

        string blockedReason = GetBlockedReason(isPositiveMoment);
        if(blockedReason != null)
        {
            Debug.Log($"ReviewPrompter: not prompting ({blockedReason}).");
            return;
        }

        RequestReview();
    }

    /// <summary> Returns why a prompt isn't allowed right now, or null when every gate passes. </summary>
    private string GetBlockedReason(bool isPositiveMoment)
    {
        if(!isPositiveMoment) return "not a positive moment";

        if(gamesPlayed < minGamesPlayed) return $"games played {gamesPlayed} < {minGamesPlayed}";

        if(!TryGetTicks(FirstLaunchKey, out DateTime firstLaunch)) return "first launch time missing";
        double daysSinceInstall = (DateTime.UtcNow - firstLaunch).TotalDays;
        if(daysSinceInstall < minDaysSinceInstall) return $"{daysSinceInstall:F1} days since install < {minDaysSinceInstall}";

        if(PlayerPrefs.GetString(LastPromptVersionKey, string.Empty) == Application.version)
            return $"already prompted on version {Application.version}";

        if(TryGetTicks(LastPromptTicksKey, out DateTime lastPrompt))
        {
            double daysSincePrompt = (DateTime.UtcNow - lastPrompt).TotalDays;
            if(daysSincePrompt < minDaysBetweenPrompts) return $"{daysSincePrompt:F1} days since last prompt < {minDaysBetweenPrompts}";
        }

        return null;
    }

    private void RequestReview()
    {
        // Recorded before the request: the OS decides whether to show it and we can't find out.
        PlayerPrefs.SetString(LastPromptTicksKey, DateTime.UtcNow.Ticks.ToString());
        PlayerPrefs.SetString(LastPromptVersionKey, Application.version);

        AnalyticsService.Instance.LogEvent("review_prompt_requested", "games_played", gamesPlayed);
        Debug.Log("ReviewPrompter: requesting review.");

#if UNITY_EDITOR
        Debug.Log("ReviewPrompter: review requested (native prompt only shows on device).");
#elif UNITY_IOS
        UnityEngine.iOS.Device.RequestStoreReview();
#elif UNITY_ANDROID && GOOGLE_PLAY_REVIEW
        StartCoroutine(LaunchAndroidReview());
#endif
    }

#if UNITY_ANDROID && GOOGLE_PLAY_REVIEW && !UNITY_EDITOR
    private IEnumerator LaunchAndroidReview()
    {
        Google.Play.Review.ReviewManager reviewManager = new Google.Play.Review.ReviewManager();

        var requestFlow = reviewManager.RequestReviewFlow();
        yield return requestFlow;
        if(requestFlow.Error != Google.Play.Review.ReviewErrorCode.NoError)
        {
            Debug.LogWarning($"ReviewPrompter: RequestReviewFlow failed: {requestFlow.Error}");
            yield break;
        }

        var launchFlow = reviewManager.LaunchReviewFlow(requestFlow.GetResult());
        yield return launchFlow;

        // NoError only means the flow finished; Google never says whether the dialog was shown or a review submitted.
        Debug.Log($"ReviewPrompter: LaunchReviewFlow finished: {launchFlow.Error}");
    }
#endif

    private static bool TryGetTicks(string key, out DateTime time)
    {
        time = default;
        if(!long.TryParse(PlayerPrefs.GetString(key, string.Empty), out long ticks)) return false;

        time = new DateTime(ticks, DateTimeKind.Utc);
        return true;
    }
}
