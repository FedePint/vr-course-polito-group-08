using UnityEngine;
using UnityEngine.Audio;

/// Musica d'intro all'avvio; al risveglio (VRFadeScreen.onBeforeWakeUp) suona il whoosh
/// e porta il mixer sullo snapshot Office. L'iscrizione è fatta da codice qui,
/// perché Initial_Fade_Out si disattiva da solo dopo l'evento.
public class IntroAudio : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource wakeSource;
    [SerializeField] private AudioClip wakeClip;
    [SerializeField, Range(0f, 1f)] private float wakeVolume = 1f;
    [SerializeField] private VRFadeScreen fadeScreen;
    [SerializeField] private AudioMixerSnapshot officeSnapshot;
    [SerializeField] private float transitionTime = 4f;

    private bool _woken;

    private void OnEnable()
    {
        if (fadeScreen != null)
            fadeScreen.onBeforeWakeUp.AddListener(OnWakeUp);
    }

    private void OnDisable()
    {
        if (fadeScreen != null)
            fadeScreen.onBeforeWakeUp.RemoveListener(OnWakeUp);
    }

    private void Start()
    {
        if (musicSource != null && !musicSource.isPlaying)
            musicSource.Play();
    }

    private void OnWakeUp()
    {
        if (_woken) return;
        _woken = true;

        if (wakeSource != null && wakeClip != null)
        {
            wakeSource.pitch = 1f;
            wakeSource.PlayOneShot(wakeClip, wakeVolume);
        }

        if (officeSnapshot != null)
            officeSnapshot.TransitionTo(transitionTime);
    }
}
