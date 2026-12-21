using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// Tick leggero quando un interactor entra in hover.
[RequireComponent(typeof(XRBaseInteractable))]
public class HoverAudio : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip hoverClip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.4f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    private XRBaseInteractable _interactable;

    private void Awake()
    {
        _interactable = GetComponent<XRBaseInteractable>();
    }

    private void OnEnable()
    {
        if (_interactable != null)
            _interactable.hoverEntered.AddListener(OnHoverEntered);
    }

    private void OnDisable()
    {
        if (_interactable != null)
            _interactable.hoverEntered.RemoveListener(OnHoverEntered);
    }

    private void OnHoverEntered(HoverEnterEventArgs _)
    {
        if (source == null || hoverClip == null) return;
        source.pitch = Random.Range(pitchRange.x, pitchRange.y);
        source.PlayOneShot(hoverClip, volume);
    }
}
