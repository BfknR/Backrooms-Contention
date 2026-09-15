using UnityEngine;

public static class ScreenBounds
{

    public static Rect GetCenterZone(GameConfig config)
    {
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

        Rect centerZone = new Rect(
            fullMinX + marginX,
            fullMinY + marginY,
            width - marginX * 2f,
            height - marginY * 2f
        );

        return centerZone;
    }

    public static Rect GetFullScreenBounds()
    {
        Camera cam = Camera.main;
        float height = cam.orthographicSize * 2f;
        float width = height * cam.aspect;
        Vector3 center = cam.transform.position;

        return new Rect(center.x - width / 2f, center.y - height / 2f, width, height);
    }

    public static Vector3 GetNearestHorizontalScreenExitPoint(Vector3 fromPosition, float exitMargin = 2f)
    {
        Rect screen = GetFullScreenBounds();

        float distLeft = fromPosition.x - screen.xMin;
        float distRight = screen.xMax - fromPosition.x;

        float minDist = Mathf.Min(distLeft, distRight);

        if (minDist == distLeft) return new Vector3(screen.xMin - exitMargin, fromPosition.y, 0f);
        return new Vector3(screen.xMax + exitMargin, fromPosition.y, 0f);
    }
}