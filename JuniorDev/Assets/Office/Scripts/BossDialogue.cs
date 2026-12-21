using System.Collections;
using TMPro;
using UnityEngine;

public class BossDialogue : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject dialogueCanvas;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Audio (Undertale / Animal Crossing)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioLowPassFilter lowPassFilter;
    [SerializeField] private AudioClip blipClip;
    [SerializeField] private float muffledCutoff = 450f;
    [SerializeField] private float normalCutoff = 22000f;
    [SerializeField] private int blipEveryNChars = 2;
    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.15f;

    [Header("Typewriter")]
    [SerializeField] private float charsPerSecond = 28f;
    [SerializeField] private float delayBetweenLines = 1.2f;
    [SerializeField] private bool hideCanvasWhenDone = true;

    [Header("Bocca (Blend Shapes - opzionale)")]
    [SerializeField] private SkinnedMeshRenderer faceRenderer;
    [SerializeField] private int mouthBlendShapeIndex = -1;
    [SerializeField] private float mouthOpenWeight = 100f;

    [Header("Dialogo")]
    [TextArea(2, 4)]
    [SerializeField] private string[] lines =
    {
        "Ehi! Ti sei addormentato di nuovo?!",
        "Abbiamo tre giochi da sistemare oggi, muoviti!"
    };

    private Coroutine _dialogueRoutine;

    private void Awake()
    {
        if (dialogueCanvas != null)
            dialogueCanvas.SetActive(false);
    }

    public void SetMuffled(bool muffled)
    {
        if (lowPassFilter != null)
            lowPassFilter.cutoffFrequency = muffled ? muffledCutoff : normalCutoff;
    }

    public void PlaySingleMuffledCall(string text = "Ehi...!")
    {
        SetMuffled(true);
        if (_dialogueRoutine != null) StopCoroutine(_dialogueRoutine);
        _dialogueRoutine = StartCoroutine(PlayLinesRoutine(new[] { text }, showCanvas: false));
    }

    public void StartDialogue()
    {
        SetMuffled(false);
        if (_dialogueRoutine != null) StopCoroutine(_dialogueRoutine);
        _dialogueRoutine = StartCoroutine(PlayLinesRoutine(lines, showCanvas: true));
    }

    private IEnumerator PlayLinesRoutine(string[] linesToPlay, bool showCanvas)
    {
        if (dialogueCanvas != null)
            dialogueCanvas.SetActive(showCanvas);

        float charDelay = charsPerSecond > 0f ? 1f / charsPerSecond : 0.03f;

        foreach (string line in linesToPlay)
        {
            if (dialogueText != null)
            {
                dialogueText.maxVisibleCharacters = int.MaxValue;
                dialogueText.text = "";
            }

            int charCount = 0;
            for (int i = 0; i < line.Length; i++)
            {
                if (dialogueText != null)
                    dialogueText.text = line.Substring(0, i + 1);

                char c = line[i];
                if (!char.IsWhiteSpace(c))
                {
                    if (charCount % Mathf.Max(1, blipEveryNChars) == 0)
                    {
                        PlayBlip();
                        SetMouthWeight(mouthOpenWeight);
                    }
                    else
                    {
                        SetMouthWeight(0f);
                    }
                    charCount++;
                }

                yield return new WaitForSeconds(charDelay);
            }

            SetMouthWeight(0f);
            yield return new WaitForSeconds(delayBetweenLines);
        }

        if (hideCanvasWhenDone && dialogueCanvas != null)
            dialogueCanvas.SetActive(false);

        _dialogueRoutine = null;
    }

    private void PlayBlip()
    {
        if (audioSource == null || blipClip == null) return;
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(blipClip);
    }

    private void SetMouthWeight(float weight)
    {
        if (faceRenderer != null && mouthBlendShapeIndex >= 0)
            faceRenderer.SetBlendShapeWeight(mouthBlendShapeIndex, weight);
    }
}
