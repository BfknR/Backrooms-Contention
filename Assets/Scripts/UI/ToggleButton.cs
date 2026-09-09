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

    public void SetOverlay(bool active) => overlay.SetActive(active);
}