using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Animator))]
public class TabletPowerToggle : MonoBehaviour
{
    [Header("Animator")]
    [SerializeField] private string turnOnParam = "Turn_on";
    [SerializeField] private bool startOn = false;

    [Header("Input (Meta Quest 3 / Input System)")]
    [Tooltip("Opzionale: se vuoto, usa automaticamente il Primary Button (X) del controller sinistro.")]
    [SerializeField] private InputActionReference toggleAction;

    [Header("Presa in mano")]
    [Tooltip("Se attivo, il pulsante funziona solo mentre il tablet è in mano.")]
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private bool requireHeldToToggle = true;

    private Animator _animator;
    private InputAction _leftPrimaryButtonAction;
    private bool _isHeld;
    private bool _isOn;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _isOn = startOn;
        _animator.SetBool(turnOnParam, _isOn);

        _leftPrimaryButtonAction = new InputAction(
            "LeftPrimaryButton",
            InputActionType.Button,
            "<XRController>{LeftHand}/primaryButton"
        );
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnReleased);
        }

        if (toggleAction != null)
        {
            toggleAction.action.Enable();
            toggleAction.action.performed += OnTogglePerformed;
        }

        _leftPrimaryButtonAction.Enable();
        _leftPrimaryButtonAction.performed += OnTogglePerformed;
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnReleased);
        }

        if (toggleAction != null)
        {
            toggleAction.action.performed -= OnTogglePerformed;
            toggleAction.action.Disable();
        }

        _leftPrimaryButtonAction.performed -= OnTogglePerformed;
        _leftPrimaryButtonAction.Disable();
    }

    private void OnGrabbed(SelectEnterEventArgs _) => _isHeld = true;
    private void OnReleased(SelectExitEventArgs _) => _isHeld = false;

    private void OnTogglePerformed(InputAction.CallbackContext _)
    {
        if (requireHeldToToggle && grabInteractable != null && !_isHeld)
            return;

        TogglePower();
    }

    private void TogglePower()
    {
        _isOn = !_isOn;
        _animator.SetBool(turnOnParam, _isOn);
    }
}