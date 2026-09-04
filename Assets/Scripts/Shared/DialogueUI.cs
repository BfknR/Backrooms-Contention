using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Button backgroundTapCatcher;
    [SerializeField] private AudioSource typeSfxSource;
    [SerializeField] private AudioClip[] typeSounds;

    [SerializeField] private float charactersPerSecond = 30f;
    [SerializeField] private int playSoundEveryNCharacters = 3;
    [SerializeField] private float bounceHeight = 8f;
    [SerializeField] private float bounceDuration = 0.15f;

    private Action onAdvance;
    private Coroutine revealCoroutine;
    private bool isRevealing;

    private void Awake()
    {
        backgroundTapCatcher.onClick.AddListener(HandleTap);
        dialoguePanel.SetActive(false);
    }

    public void ShowLine(string text, bool blockScreen, Action onAdvanceCallback)
    {
        dialoguePanel.SetActive(true);
        onAdvance = onAdvanceCallback;

        if(blockScreen) InputBlocker.SetBlocking(true);

        if(revealCoroutine != null) StopCoroutine(revealCoroutine);

        revealCoroutine = StartCoroutine(RevealText(text));
    }

    public void Hide()
    {
        if(revealCoroutine != null) StopCoroutine(revealCoroutine);
        
        dialoguePanel.SetActive(false);
        InputBlocker.SetBlocking(false);
    }

    private void HandleTap()
    {
        if (isRevealing)
        {
            if(revealCoroutine != null) StopCoroutine(revealCoroutine);

            dialogueText.maxVisibleCharacters = dialogueText.textInfo.characterCount;
            isRevealing = false;
            return;
        }

        onAdvance?.Invoke();
    }

    private IEnumerator RevealText(string text)
    {
        isRevealing = true;
        dialogueText.text = text;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();

        TMP_TextInfo textInfo = dialogueText.textInfo;
        int totalVisibleCharacters = textInfo.characterCount;
        float delay = 1f / charactersPerSecond;

        for(int i = 0; i < totalVisibleCharacters; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;
            dialogueText.ForceMeshUpdate();

            TMP_CharacterInfo charInfo = dialogueText.textInfo.characterInfo[i];
            Vector3[] verts = dialogueText.textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;
            Vector3[] restBaseline = new Vector3[4];
            for(int v = 0; v < 4; v++)
                restBaseline[v] = verts[charInfo.vertexIndex + v];

            if(typeSounds.Length > 0 && i % playSoundEveryNCharacters == 0)
            {
                AudioClip clip = typeSounds[UnityEngine.Random.Range(0, typeSounds.Length)];
                typeSfxSource.pitch = 1.5f;
                typeSfxSource.PlayOneShot(clip);
            }

            StartCoroutine(BounceCharacter(i, restBaseline));

            yield return new WaitForSeconds(delay);
        }

        isRevealing = false;
    }

    private IEnumerator BounceCharacter(int charIndex, Vector3[] restBaseline)
    {
        TMP_TextInfo textInfo = dialogueText.textInfo;

        if(charIndex >= textInfo.characterCount) yield break;
        TMP_CharacterInfo charInfo = textInfo.characterInfo[charIndex];
        if(!charInfo.isVisible) yield break;

        int materialIndex = charInfo.materialReferenceIndex;
        int vertexIndex = charInfo.vertexIndex;
        
        float elapsed = 0f;

        while(elapsed < bounceDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / bounceDuration;
            float offset = Mathf.Sin(t * Mathf.PI) * bounceHeight;

            TMP_TextInfo currentInfo = dialogueText.textInfo;
            if(charIndex >= currentInfo.characterCount) yield break;

            Vector3[] currentVertices = currentInfo.meshInfo[materialIndex].vertices;
            for(int v = 0; v < 4; v++)
                currentVertices[vertexIndex + v] = restBaseline[v] + new Vector3(0, offset, 0);
            
            dialogueText.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
            yield return null;
        }

        TMP_TextInfo finalInfo = dialogueText.textInfo;
        if(charIndex < finalInfo.characterCount)
        {
            Vector3[] finalVertices = finalInfo.meshInfo[materialIndex].vertices;
            for(int v = 0; v < 4; v++)
                finalVertices[vertexIndex + v] = restBaseline[v];
            
            dialogueText.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        }
    }
}