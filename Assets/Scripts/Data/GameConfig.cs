using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Config/Game Config")]
public class GameConfig : ScriptableObject
{
    [Header("Patient lifecycle")]
    public float baseTimeoutSeconds;
    public float baseWanderSpeed;

    [Header("Center Zone (normalized margins, 0-1)")]
    [Range(0f, 0.5f)] public float horizontalMarginPercent = 0.25f;
    [Range(0f, 0.5f)] public float verticalMarginPercent = 0.15f;
}