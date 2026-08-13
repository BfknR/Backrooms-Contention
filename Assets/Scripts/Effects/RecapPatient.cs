using UnityEngine;

public class RecapPatient : MonoBehaviour
{
    public void SetColor(PatientColor color)
    {
        if (TryGetComponent<SpriteRenderer>(out var spriteRenderer))
            spriteRenderer.color = color == PatientColor.Red ? Color.red : Color.blue;
    }
}