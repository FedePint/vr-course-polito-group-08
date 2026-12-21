using System.Collections;
using UnityEngine;

public class IntroSequenceManager : MonoBehaviour
{
    [Header("Riferimenti")]
    [SerializeField] private VRFadeScreen fadeScreen;
    [SerializeField] private Animator bossAnimator;
    [SerializeField] private BossDialogue bossDialogue;
    [SerializeField] private GameObject[] wakeCueObjects;

    [Header("Parametri Boss")]
    [SerializeField] private string isAngryParam = "Is_Angry";
    [SerializeField] private float angryDuration = 3.5f;

    [Header("Tempi Sequenza (in ordine)")]
    [SerializeField] private float firstCallDelay = 1.0f;
    [SerializeField] private float secondCallDelay = 2.0f;
    [SerializeField] private float delayBeforeWakeUp = 0.5f;
    [SerializeField] private float preWakeAngryLeadTime = 0.25f;

    [Header("Fade Lineare WakeUpCue")]
    [SerializeField] private float cueFadeInDuration = 0.35f;
    [SerializeField] private float cueHoldDuration = 0.6f;
    [SerializeField] private float cueFadeOutDuration = 0.35f;

    private Coroutine _angryRoutine;
    private CanvasGroup[] _cueCanvasGroups;

    private void Start()
    {
        if (wakeCueObjects != null)
        {
            _cueCanvasGroups = new CanvasGroup[wakeCueObjects.Length];
            for (int i = 0; i < wakeCueObjects.Length; i++)
            {
                if (wakeCueObjects[i] == null) continue;
                var cg = wakeCueObjects[i].GetComponent<CanvasGroup>();
                if (cg == null) cg = wakeCueObjects[i].AddComponent<CanvasGroup>();
                cg.alpha = 0f;
                _cueCanvasGroups[i] = cg;
                wakeCueObjects[i].SetActive(false);
            }
        }

        StartCoroutine(FullIntroSequence());
    }

    private IEnumerator FullIntroSequence()
    {
        // 1. Prima chiamata ovattata
        if (firstCallDelay > 0f)
            yield return new WaitForSeconds(firstCallDelay);

        if (bossDialogue != null)
            bossDialogue.PlaySingleMuffledCall("Ehi...");
        yield return StartCoroutine(FadeCueRoutine());

        // 2. Seconda chiamata ovattata
        if (secondCallDelay > 0f)
            yield return new WaitForSeconds(secondCallDelay);

        if (bossDialogue != null)
            bossDialogue.PlaySingleMuffledCall("Ehi, sveglia...!");
        yield return StartCoroutine(FadeCueRoutine());

        // 3. Pausa prima del risveglio
        if (delayBeforeWakeUp > 0f)
            yield return new WaitForSeconds(delayBeforeWakeUp);

        // 4. Attiva Is_Angry un attimo prima che sparisca la sfera
        StartBossAngry();
        if (preWakeAngryLeadTime > 0f)
            yield return new WaitForSeconds(preWakeAngryLeadTime);

        // 5. Sparisce la sfera e parte il dialogo principale
        if (fadeScreen != null)
            fadeScreen.WakeUpInstant();

        if (bossDialogue != null)
            bossDialogue.StartDialogue();
    }

    private IEnumerator FadeCueRoutine()
    {
        if (wakeCueObjects == null || wakeCueObjects.Length == 0) yield break;

        SetCuesActive(true);

        // Fade In lineare
        float t = 0f;
        while (t < cueFadeInDuration)
        {
            t += Time.deltaTime;
            float alpha = cueFadeInDuration > 0f ? Mathf.Clamp01(t / cueFadeInDuration) : 1f;
            SetCuesAlpha(alpha);
            yield return null;
        }
        SetCuesAlpha(1f);

        // Hold
        if (cueHoldDuration > 0f)
            yield return new WaitForSeconds(cueHoldDuration);

        // Fade Out lineare
        t = 0f;
        while (t < cueFadeOutDuration)
        {
            t += Time.deltaTime;
            float alpha = cueFadeOutDuration > 0f ? 1f - Mathf.Clamp01(t / cueFadeOutDuration) : 0f;
            SetCuesAlpha(alpha);
            yield return null;
        }
        SetCuesAlpha(0f);

        SetCuesActive(false);
    }

    private void SetCuesActive(bool active)
    {
        if (wakeCueObjects == null) return;
        foreach (var obj in wakeCueObjects)
        {
            if (obj != null) obj.SetActive(active);
        }
    }

    private void SetCuesAlpha(float alpha)
    {
        if (_cueCanvasGroups == null) return;
        foreach (var cg in _cueCanvasGroups)
        {
            if (cg != null) cg.alpha = alpha;
        }
    }

    public void StartBossAngry()
    {
        if (bossAnimator == null) return;

        bossAnimator.SetBool(isAngryParam, true);

        if (angryDuration > 0f)
        {
            if (_angryRoutine != null)
                StopCoroutine(_angryRoutine);
            _angryRoutine = StartCoroutine(ResetAngryAfterDelay());
        }
    }

    public void StopBossAngry()
    {
        if (_angryRoutine != null)
        {
            StopCoroutine(_angryRoutine);
            _angryRoutine = null;
        }

        if (bossAnimator != null)
            bossAnimator.SetBool(isAngryParam, false);
    }

    private IEnumerator ResetAngryAfterDelay()
    {
        yield return new WaitForSeconds(angryDuration);
        bossAnimator.SetBool(isAngryParam, false);
        _angryRoutine = null;
    }
}
