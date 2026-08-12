using UnityEngine;

public static class ScreenBounds
{
    private static Rect cachedZone;
    private static int cachedWidth;
    private static int cachedHeight;

    public static Rect GetCenterZone(GameConfig config)
    {
        if (Screen.width == cachedWidth && Screen.height == cachedHeight)
            return cachedZone;

        Camera cam = Camera.main;
        float height = cam.orthographicSize * 2f;
        float width = height * cam.aspect;

        Vector3 center = cam.transform.position;
        float fullMinX = center.x - width / 2f;
        float fullMaxX = center.x + width / 2f;
        float fullMinY = center.y - height / 2f;
        float fullMaxY = center.y + height / 2f;

        float marginX = width * config.horizontalMarginPercent;
        float marginY = height * config.verticalMarginPercent;

        cachedZone = new Rect(
            fullMinX + marginX,
            fullMinY + marginY,
            width - marginX * 2f,
            height - marginY * 2f
        );

        cachedWidth = Screen.width;
        cachedHeight = Screen.height;

        return cachedZone;
    }
}