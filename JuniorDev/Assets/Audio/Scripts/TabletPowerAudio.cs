using UnityEngine;

/// Osserva il parametro bool dell'Animator del tablet (gestito da TabletPowerToggle)
/// e suona on/off quando cambia. Non modifica TabletPowerToggle.
public class TabletPowerAudio : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string turnOnParam = "Turn_on";
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip onClip;
    [SerializeField] private AudioClip offClip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.98f, 1.02f);

    private bool _initialized;
    private bool _lastState;
    private int _paramHash;

    private void Awake()
    {
        _paramHash = Animator.StringToHash(turnOnParam);
    }

    private void OnEnable()
    {
        _initialized = false;
    }

    private void Update()
    {
        if (animator == null || !animator.isActiveAndEnabled) return;

        bool state = animator.GetBool(_paramHash);
        if (!_initialized)
        {
            _lastState = state;
            _initialized = true;
            return;
        }

        if (state == _lastState) return;
        _lastState = state;

        AudioClip clip = state ? onClip : offClip;
        if (source == null || clip == null) return;
        source.pitch = Random.Range(pitchRange.x, pitchRange.y);
        source.PlayOneShot(clip, volume);
    }
}
