using DG.Tweening;
using TMPro;
using UnityEngine;

public class CountingText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private float wobbleScale = 1.3f;
    [SerializeField] private float wobbleDuration = 0.15f;

    private int currentValue;

    public void ResetCount()
    {
        SetStartingValue(0);
    }

    public void Increment()
    {
        Debug.Log($"Incrementing count from {currentValue} to {currentValue + 1} in object {gameObject.name}");
        currentValue++;
        countText.text = currentValue.ToString();
        
        countText.transform.DOKill();
        countText.transform.localScale = Vector3.one;
        countText.transform.DOPunchScale(Vector3.one * (wobbleScale - 1f), wobbleDuration, 1, 0f);
    }

    public void SetStartingValue(int value)
    {
        currentValue = value;
        countText.text = currentValue.ToString();
        countText.transform.localScale = Vector3.one;
    }
}