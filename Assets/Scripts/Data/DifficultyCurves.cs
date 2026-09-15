using UnityEngine;

[CreateAssetMenu(fileName = "DifficultyCurves", menuName = "Config/Difficulty Curves")]
public class DifficultyCurves : ScriptableObject
{
    public AnimationCurve spawnIntervalCurve;
    public float patientSpeed;

    public float secondDoorActivationTime;
}