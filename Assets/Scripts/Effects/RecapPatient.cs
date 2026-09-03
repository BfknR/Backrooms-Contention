using Spine.Unity;
using UnityEngine;

public class RecapPatient : MonoBehaviour
{
    public void SetColor(PatientColor color)
    {
        SkeletonGraphic patient = GetComponent<SkeletonGraphic>();
        patient.Skeleton.SetSkin(color == PatientColor.Blue ? "03_blue" : "02_red");
    }
}