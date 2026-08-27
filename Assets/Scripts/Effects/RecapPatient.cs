using Spine.Unity;
using UnityEngine;

public class RecapPatient : MonoBehaviour
{
    public void SetColor(PatientColor color)
    {
        SkeletonAnimation patient = GetComponent<SkeletonAnimation>();
        patient.skeleton.SetSkin(color == PatientColor.Blue ? "03_blue" : "02_red");
    }
}