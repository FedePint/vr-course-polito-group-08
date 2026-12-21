using UnityEngine;

/// Suona una clip casuale all'urto, con volume proporzionale alla velocità relativa.
public class ImpactAudio : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip[] clips;
    [Tooltip("Sotto questa velocità relativa (m/s) nessun suono.")]
    [SerializeField] private float minSpeed = 0.3f;
    [Tooltip("Velocità relativa (m/s) a cui si raggiunge maxVolume.")]
    [SerializeField] private float loudSpeed = 4f;
    [SerializeField, Range(0f, 1f)] private float maxVolume = 1f;
    [SerializeField] private float cooldown = 0.08f;
    [Tooltip("Secondi dopo l'avvio in cui gli urti vengono ignorati (assestamento).")]
    [SerializeField] private float startupMute = 0.5f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.92f, 1.08f);

    private float _nextAllowedTime;
    private float _enabledTime;

    private void OnEnable()
    {
        _enabledTime = Time.time;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (source == null || clips == null || clips.Length == 0) return;
        if (Time.time - _enabledTime < startupMute) return;
        if (Time.time < _nextAllowedTime) return;

        float v = collision.relativeVelocity.magnitude;
        if (v < minSpeed) return;

        float range = Mathf.Max(0.0001f, loudSpeed - minSpeed);
        float vol = Mathf.Clamp01((v - minSpeed) / range) * maxVolume;
        if (vol <= 0f) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;

        source.pitch = Random.Range(pitchRange.x, pitchRange.y);
        source.PlayOneShot(clip, vol);
        _nextAllowedTime = Time.time + cooldown;
    }
}
