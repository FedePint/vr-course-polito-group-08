using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// Pressione del bottone: click immediato, poi dopo un breve ritardo l'erogazione del caffè.
/// Durante l'erogazione le nuove pressioni suonano solo il click.
[RequireComponent(typeof(XRBaseInteractable))]
public class CoffeeMachineAudio : MonoBehaviour
{
    [SerializeField] private AudioSource buttonSource;
    [SerializeField] private AudioClip clickClip;
    [SerializeField, Range(0f, 1f)] private float clickVolume = 1f;
    [SerializeField] private AudioSource brewSource;
    [SerializeField] private AudioClip brewClip;
    [SerializeField, Range(0f, 1f)] private float brewVolume = 1f;
    [SerializeField] private float brewDelay = 0.2f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.92f, 1.08f);

    private XRBaseInteractable _interactable;
    private bool _brewing;

    private void Awake()
    {
        _interactable = GetComponent<XRBaseInteractable>();
    }

    private void OnEnable()
    {
        if (_interactable != null)
            _interactable.selectEntered.AddListener(OnPressed);
    }

    private void OnDisable()
    {
        if (_interactable != null)
            _interactable.selectEntered.RemoveListener(OnPressed);
        StopAllCoroutines();
        _brewing = false;
    }

    private void OnPressed(SelectEnterEventArgs _)
    {
        if (buttonSource != null && clickClip != null)
        {
            buttonSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
            buttonSource.PlayOneShot(clickClip, clickVolume);
        }

        if (_brewing || (brewSource != null && brewSource.isPlaying)) return;
        StartCoroutine(BrewRoutine());
    }

    private IEnumerator BrewRoutine()
    {
        _brewing = true;
        yield return new WaitForSeconds(brewDelay);

        if (brewSource != null && brewClip != null)
        {
            brewSource.pitch = 1f;
            brewSource.PlayOneShot(brewClip, brewVolume);
            yield return new WaitForSeconds(brewClip.length);
        }
        _brewing = false;
    }
}
