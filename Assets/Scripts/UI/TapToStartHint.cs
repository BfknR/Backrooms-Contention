using UnityEngine;
using UnityEngine.UI;

public class TapToStartHint : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Sprite frameA;
    [SerializeField] private Sprite frameB;
    [SerializeField] private float frameDuration = 0.4f;

    private float timer;
    private bool showingA = true;

    private void OnEnable()
    {
        timer = 0f;
        showingA = true;
        image.sprite = frameA;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer < frameDuration) return;

        timer = 0f;
        showingA = !showingA;
        image.sprite = showingA ? frameA : frameB;
    }
}