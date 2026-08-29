using UnityEngine;

[CreateAssetMenu(fileName = "AdConfig", menuName = "Config/Ad Config")]
public class AdConfig : ScriptableObject
{
    public string interstitialAdUnitId;
    public string bannerAdUnitID;
}