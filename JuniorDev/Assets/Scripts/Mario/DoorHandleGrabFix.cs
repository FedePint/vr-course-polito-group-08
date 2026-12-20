using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
public class DoorHandleGrabFix : MonoBehaviour
{
    [Header("Riferimenti")]
    [SerializeField] private Transform visualHandle;

    [Header("Limite di sgancio")]
    [Tooltip("Distanza massima tra il punto afferrato e la maniglia reale prima di forzare il rilascio.")]
    [SerializeField] private float maxDriftDistance = 0.45f;

    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        grabInteractable.selectExited.AddListener(OnSelectExited);
    }

    private void OnDisable()
    {
        grabInteractable.selectExited.RemoveListener(OnSelectExited);
    }

    private void Update()
    {
        if (!grabInteractable.isSelected || visualHandle == null)
            return;

        if (Vector3.Distance(transform.position, visualHandle.position) > maxDriftDistance)
        {
            ForceRelease();
        }
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        ResetToVisualHandle();
    }

    private void ForceRelease()
    {
        if (grabInteractable.interactionManager != null && grabInteractable.firstInteractorSelecting != null)
        {
            grabInteractable.interactionManager.SelectExit(
                grabInteractable.firstInteractorSelecting,
                grabInteractable
            );
        }
    }

    private void ResetToVisualHandle()
    {
        if (visualHandle == null)
            return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = visualHandle.position;
        rb.rotation = visualHandle.rotation;
        transform.SetPositionAndRotation(visualHandle.position, visualHandle.rotation);
    }
}
