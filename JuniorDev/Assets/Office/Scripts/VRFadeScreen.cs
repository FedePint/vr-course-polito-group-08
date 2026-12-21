using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Renderer))]
public class VRFadeScreen : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private bool fadeOnStart = true;
    [SerializeField] private float initialBlackDelay = 5.0f;
    [SerializeField] private float preWakeEventLeadTime = 0.25f;

    [Header("Events")]
    public UnityEvent onBeforeWakeUp;

    private Material _material;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private void Awake()
    {
        _material = GetComponent<Renderer>().material;
        SetAlpha(1f);
    }

    private void Start()
    {
        if (fadeOnStart)
            StartCoroutine(WakeUpSequence());
    }

    public IEnumerator WakeUpSequence()
    {
        SetAlpha(1f);

        float waitBeforeEvent = Mathf.Max(0f, initialBlackDelay - preWakeEventLeadTime);
        if (waitBeforeEvent > 0f)
            yield return new WaitForSeconds(waitBeforeEvent);

        // Attiva Is_Angry pochissimo prima che la sfera scompaia
        onBeforeWakeUp?.Invoke();

        float remainingWait = Mathf.Min(initialBlackDelay, preWakeEventLeadTime);
        if (remainingWait > 0f)
            yield return new WaitForSeconds(remainingWait);

        // Scompare istantaneamente
        SetAlpha(0f);
        gameObject.SetActive(false);
    }

    public void WakeUpInstant()
    {
        StopAllCoroutines();
        SetAlpha(0f);
        gameObject.SetActive(false);
    }

    public void FadeToBlack(float duration = 1f)
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(GetAlpha(), 1f, duration));
    }

    public void FadeFromBlack(float duration = 1.5f)
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(FadeFromBlackAndDisable(duration));
    }

    private IEnumerator FadeFromBlackAndDisable(float duration)
    {
        yield return FadeRoutine(GetAlpha(), 0f, duration);
        gameObject.SetActive(false);
    }

    private IEnumerator FadeRoutine(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;
            SetAlpha(Mathf.Lerp(from, to, t));
            yield return null;
        }
        SetAlpha(to);
    }

    private float GetAlpha()
    {
        if (_material == null) return 0f;
        return _material.GetColor(BaseColorId).a;
    }

    private void SetAlpha(float alpha)
    {
        if (_material == null) return;
        Color c = _material.GetColor(BaseColorId);
        c.a = alpha;
        _material.SetColor(BaseColorId, c);
    }
}
