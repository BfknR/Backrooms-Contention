using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Button backgroundTapCatcher;

    private Action onAdvance;

    private void Awake()
    {
        backgroundTapCatcher.onClick.AddListener(HandleTap);
        dialoguePanel.SetActive(false);
    }

    public void ShowLine(string text, bool blockScreen, Action onAdvanceCallback)
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = text;
        onAdvance = onAdvanceCallback;

        if(blockScreen) InputBlocker.SetBlocking(true);
    }

    private void HandleTap()
    {
        onAdvance?.Invoke();
    }

    public void Hide()
    {
        dialoguePanel.SetActive(false);
    }
}