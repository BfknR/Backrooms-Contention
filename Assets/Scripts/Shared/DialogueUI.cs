using System;
using System.Collections;
using System.Collections.Generic;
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
    [SerializeField] private DialogueCharacter character;

    [SerializeField] private float charactersPerSecond = 30f;
    [SerializeField] private int playSoundEveryNCharacters = 3;
    [SerializeField] private float bounceHeight = 8f;
    [SerializeField] private float bounceDuration = 0.15f;

    private struct ActiveBounce
    {
        public int charIndex;
        public int materialIndex;
        public int vertexIndex;
        public float elapsed;
        public Vector3 v0, v1, v2, v3;
    }

    private Action onAdvance;
    private Coroutine revealCoroutine;
    private bool isRevealing;
    private readonly List<ActiveBounce> activeBounces = new List<ActiveBounce>();

    private void Awake()
    {
        backgroundTapCatcher.onClick.AddListener(HandleTap);
        dialoguePanel.SetActive(false);
    }

    public void ShowLine(string text, bool blockScreen, Action onAdvanceCallback, HandPose handPose = HandPose.Down)
    {
        dialoguePanel.SetActive(true);
        character.SetHand(handPose);
        onAdvance = onAdvanceCallback;

        if(blockScreen) InputBlocker.SetBlocking(true);

        if(revealCoroutine != null) StopCoroutine(revealCoroutine);

        revealCoroutine = StartCoroutine(AnimateText(text));
    }

    public void Hide()
    {
        if(revealCoroutine != null) StopCoroutine(revealCoroutine);

        activeBounces.Clear();
        isRevealing = false;
        dialoguePanel.SetActive(false);
        InputBlocker.SetBlocking(false);
    }

    private void HandleTap()
    {
        if (isRevealing)
        {
            if(revealCoroutine != null) StopCoroutine(revealCoroutine);

            dialogueText.maxVisibleCharacters = dialogueText.textInfo.characterCount;
            dialogueText.ForceMeshUpdate();
            activeBounces.Clear();
            character.CloseMouth();
            isRevealing = false;
            return;
        }

        onAdvance?.Invoke();
    }

    private IEnumerator AnimateText(string text)
    {
        isRevealing = true;
        activeBounces.Clear();

        dialogueText.text = text;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();

        int totalVisibleCharacters = dialogueText.textInfo.characterCount;
        float secondsPerCharacter = 1f / charactersPerSecond;
        float revealTimer = 0f;
        int nextCharIndex = 0;

        while(nextCharIndex < totalVisibleCharacters || activeBounces.Count > 0)
        {
            float dt = Time.deltaTime;

            if(nextCharIndex < totalVisibleCharacters)
            {
                revealTimer += dt;
                while(revealTimer >= secondsPerCharacter && nextCharIndex < totalVisibleCharacters)
                {
                    revealTimer -= secondsPerCharacter;
                    RevealNextCharacter(nextCharIndex);
                    nextCharIndex++;
                }
            }

            UpdateBounces(dt);

            yield return null;
        }

        character.CloseMouth();
        isRevealing = false;
    }

    private void RevealNextCharacter(int charIndex)
    {
        dialogueText.maxVisibleCharacters = charIndex + 1;
        dialogueText.ForceMeshUpdate();

        if(charIndex % playSoundEveryNCharacters == 0)
        {
            character.ToggleMouth();

            if(typeSounds.Length > 0)
            {
                AudioClip clip = typeSounds[UnityEngine.Random.Range(0, typeSounds.Length)];
                typeSfxSource.pitch = 1.5f;
                typeSfxSource.PlayOneShot(clip);
            }
        }

        TMP_CharacterInfo charInfo = dialogueText.textInfo.characterInfo[charIndex];
        if(!charInfo.isVisible) return;

        Vector3[] verts = dialogueText.textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;
        int vertexIndex = charInfo.vertexIndex;

        activeBounces.Add(new ActiveBounce
        {
            charIndex = charIndex,
            materialIndex = charInfo.materialReferenceIndex,
            vertexIndex = vertexIndex,
            elapsed = 0f,
            v0 = verts[vertexIndex],
            v1 = verts[vertexIndex + 1],
            v2 = verts[vertexIndex + 2],
            v3 = verts[vertexIndex + 3]
        });
    }

    private void UpdateBounces(float dt)
    {
        if(activeBounces.Count == 0) return;

        TMP_TextInfo textInfo = dialogueText.textInfo;

        for(int i = activeBounces.Count - 1; i >= 0; i--)
        {
            ActiveBounce bounce = activeBounces[i];

            if(bounce.charIndex >= textInfo.characterCount)
            {
                activeBounces.RemoveAt(i);
                continue;
            }

            bounce.elapsed += dt;
            Vector3[] verts = textInfo.meshInfo[bounce.materialIndex].vertices;
            int vi = bounce.vertexIndex;

            if(bounce.elapsed >= bounceDuration)
            {
                verts[vi] = bounce.v0;
                verts[vi + 1] = bounce.v1;
                verts[vi + 2] = bounce.v2;
                verts[vi + 3] = bounce.v3;
                activeBounces.RemoveAt(i);
            }
            else
            {
                float t = bounce.elapsed / bounceDuration;
                Vector3 offset = new Vector3(0f, Mathf.Sin(t * Mathf.PI) * bounceHeight, 0f);
                verts[vi] = bounce.v0 + offset;
                verts[vi + 1] = bounce.v1 + offset;
                verts[vi + 2] = bounce.v2 + offset;
                verts[vi + 3] = bounce.v3 + offset;
                activeBounces[i] = bounce;
            }
        }

        dialogueText.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }
}