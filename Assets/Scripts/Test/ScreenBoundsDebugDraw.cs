using UnityEngine;

public class ScreenBoundsDebugDraw : MonoBehaviour
{
    [SerializeField] private GameConfig config;

    private void OnDrawGizmos()
    {
        if (config == null) return;

        Rect zone = ScreenBounds.GetCenterZone(config);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            new Vector3(zone.center.x, zone.center.y, 0f),
            new Vector3(zone.width, zone.height, 0f)
        );
    }
}