using UnityEngine;

public class ToggleButton : MonoBehaviour
{
    [SerializeField] private GameObject overlay;

    public void ToggleOverlay()
    {
        if (overlay != null)
        {
            overlay.SetActive(!overlay.activeSelf);
        }
    }
}