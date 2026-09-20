using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Confetti burst for the overlay canvas (particle systems don't render there).
/// Built from plain UI Images, so it needs no prefab or art. Speeds are in screen heights so it scales with the canvas.
/// </summary>
public class RecapConfettiEffect : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private int pieceCount = 90;
    [SerializeField] private Vector2 pieceSize = new Vector2(22f, 36f);
    [SerializeField] private Vector2 lifetimeRange = new Vector2(2f, 3f);
    [SerializeField] private float launchSpeed = 1.7f;
    [SerializeField] private float gravity = 2f;
    [SerializeField] private Color[] colors =
    {
        new Color(1f, 0.25f, 0.3f), new Color(0.3f, 0.6f, 1f), new Color(1f, 0.85f, 0.2f),
        new Color(0.35f, 0.9f, 0.5f), new Color(1f, 0.5f, 0.85f), Color.white
    };

    private class Piece
    {
        public RectTransform rt;
        public Image image;
        public Color color;
        public Vector2 origin;
        public Vector2 velocity;
        public float spin;
        public float flutterSpeed;
        public float phase;
        public float life;
    }

    private GameObject _root;
    private Tween _tween;

    public void Play()
    {
        Clear();

        if (canvasRect == null)
        {
            Debug.LogError("RecapConfettiEffect: canvasRect is not assigned.");
            return;
        }

        float width = canvasRect.rect.width;
        float height = canvasRect.rect.height;

        _root = new GameObject("ConfettiBurst", typeof(RectTransform));
        RectTransform rootRt = (RectTransform)_root.transform;
        rootRt.SetParent(canvasRect, false);
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero;
        rootRt.offsetMax = Vector2.zero;

        List<Piece> pieces = new List<Piece>(pieceCount);
        float maxLife = 0f;

        for (int i = 0; i < pieceCount; i++)
        {
            // Fired upward and inward from the two bottom corners.
            bool fromLeft = i % 2 == 0;

            GameObject go = new GameObject("Piece", typeof(RectTransform), typeof(Image));
            RectTransform rt = (RectTransform)go.transform;
            rt.SetParent(rootRt, false);
            rt.sizeDelta = pieceSize * Random.Range(0.7f, 1.2f);

            Image image = go.GetComponent<Image>();
            image.raycastTarget = false;

            float angle = Random.Range(70f, 88f) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2((fromLeft ? 1f : -1f) * Mathf.Cos(angle), Mathf.Sin(angle));

            Piece piece = new Piece
            {
                rt = rt,
                image = image,
                color = colors != null && colors.Length > 0 ? colors[Random.Range(0, colors.Length)] : Color.white,
                origin = new Vector2(fromLeft ? -width * 0.5f : width * 0.5f, -height * 0.5f - rt.sizeDelta.y),
                velocity = direction * (launchSpeed * height * Random.Range(0.6f, 1f)),
                spin = Random.Range(-360f, 360f),
                flutterSpeed = Random.Range(8f, 16f),
                phase = Random.Range(0f, Mathf.PI * 2f),
                life = Random.Range(lifetimeRange.x, lifetimeRange.y)
            };

            maxLife = Mathf.Max(maxLife, piece.life);
            pieces.Add(piece);
        }

        // One tween drives every piece; DOVirtual defaults to OutQuad, so force linear time.
        _tween = DOVirtual.Float(0f, maxLife, maxLife, t => UpdatePieces(pieces, t, height))
            .SetEase(Ease.Linear)
            .SetLink(_root)
            .OnComplete(Clear);
    }

    public void Clear()
    {
        _tween?.Kill();
        _tween = null;

        if (_root != null)
            Destroy(_root);
        _root = null;
    }

    private void UpdatePieces(List<Piece> pieces, float t, float height)
    {
        float gravityUnits = gravity * height;

        foreach (Piece p in pieces)
        {
            if (t >= p.life)
            {
                p.rt.gameObject.SetActive(false);
                continue;
            }

            p.rt.anchoredPosition = p.origin + p.velocity * t + new Vector2(0f, -0.5f * gravityUnits * t * t);
            p.rt.localRotation = Quaternion.Euler(0f, 0f, p.spin * t + p.phase * Mathf.Rad2Deg);
            p.rt.localScale = new Vector3(1f, Mathf.Cos(t * p.flutterSpeed + p.phase), 1f);

            Color c = p.color;
            c.a = Mathf.Clamp01((p.life - t) / (p.life * 0.3f));
            p.image.color = c;
        }
    }
}
