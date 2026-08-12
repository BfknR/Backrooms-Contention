using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class FitBackgroundToCamera : MonoBehaviour
{
    void Start() => Fit();

#if UNITY_EDITOR
    void Update() => Fit(); // live preview in editor
#endif

    void Fit()
    {
        var sr = GetComponent<SpriteRenderer>();
        var cam = Camera.main;
        if (sr == null || cam == null || !cam.orthographic) return;

        float worldHeight = cam.orthographicSize * 2f;
        float worldWidth = worldHeight * cam.aspect;

        Vector2 spriteSize = sr.sprite.bounds.size;
        transform.localScale = new Vector3(
            worldWidth / spriteSize.x,
            worldHeight / spriteSize.y,
            1f
        );
    }
}