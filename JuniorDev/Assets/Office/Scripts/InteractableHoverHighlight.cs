using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRBaseInteractable))]
public class InteractableHoverHighlight : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material hoverMaterial;

    private XRBaseInteractable interactable;
    private Vector3 initialScale;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        initialScale = transform.localScale;
    }

    private void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnHoverEnter);
        interactable.hoverExited.AddListener(OnHoverExit);
    }

    private void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEnter);
        interactable.hoverExited.RemoveListener(OnHoverExit);
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        if (targetRenderer != null && hoverMaterial != null)
            targetRenderer.material = hoverMaterial;

        transform.localScale = initialScale * 1.15f;
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        if (targetRenderer != null && normalMaterial != null)
            targetRenderer.material = normalMaterial;

        transform.localScale = initialScale;
    }
}