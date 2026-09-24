using TMPro;
using UnityEngine;

/// <summary>
/// Add to any TextMeshPro text. Every <see cref="interval"/> seconds a bounce wave
/// travels through the characters, left to right.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class WaveBounceText : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float interval = 2f;
    [SerializeField] private float initialDelay = 0f;
    [SerializeField] private float bounceDuration = 0.4f;
    [SerializeField] private float delayPerCharacter = 0.05f;
    [SerializeField] private bool useUnscaledTime = true;

    [Header("Bounce")]
    [SerializeField] private float bounceHeight = 12f;
    [SerializeField] private bool skipSpaces = true;

    private TMP_Text text;
    private float timer;
    private bool waving;

    private float Dt => useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        timer = -initialDelay;
        waving = false;
    }

    private void OnDisable()
    {
        if (waving && text != null)
        {
            waving = false;
            text.ForceMeshUpdate();
        }
    }

    private void LateUpdate()
    {
        timer += Dt;

        if (!waving)
        {
            if (timer < interval) return;
            timer = 0f;
            waving = true;
        }

        text.ForceMeshUpdate();
        TMP_TextInfo info = text.textInfo;

        int visibleIndex = 0;
        float lastEnd = 0f;

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo c = info.characterInfo[i];
            if (!c.isVisible)
            {
                if (!skipSpaces) visibleIndex++;
                continue;
            }

            float t = (timer - visibleIndex * delayPerCharacter) / bounceDuration;
            lastEnd = Mathf.Max(lastEnd, (visibleIndex * delayPerCharacter) + bounceDuration);
            visibleIndex++;

            if (t <= 0f || t >= 1f) continue;

            // Up and back down; sin arc gives a smooth bounce.
            Vector3 offset = new Vector3(0f, Mathf.Sin(t * Mathf.PI) * bounceHeight, 0f);

            Vector3[] verts = info.meshInfo[c.materialReferenceIndex].vertices;
            for (int v = 0; v < 4; v++)
                verts[c.vertexIndex + v] += offset;
        }

        for (int m = 0; m < info.meshInfo.Length; m++)
        {
            info.meshInfo[m].mesh.vertices = info.meshInfo[m].vertices;
            text.UpdateGeometry(info.meshInfo[m].mesh, m);
        }

        if (timer >= lastEnd)
        {
            waving = false;
            timer = 0f;
            text.ForceMeshUpdate();
        }
    }
}
