using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Apre il display (panel UI Toolkit) del tablot da sinistra verso destra animandone la larghezza
/// da 0% a 100% quando viene afferrato, e lo richiude nascondendolo quando viene rilasciato.
/// </summary>
public class TabletPowerToggle : MonoBehaviour
{
    [Header("Riferimenti")]
    [Tooltip("Opzionale: se vuoto, cerca automaticamente XRGrabInteractable sullo stesso GameObject.")]
    [SerializeField] private XRGrabInteractable grabInteractable;

    [Tooltip("Opzionale: se vuoto, cerca automaticamente il UIDocument nei figli (es. UITablotDoc).")]
    [SerializeField] private UIDocument uiDocument;

    [Tooltip("Nome del VisualElement principale del pannello nell'UXML.")]
    [SerializeField] private string panelElementName = "tablet-root";

    [Header("Transizione Display")]
    [Tooltip("Durata in secondi della transizione da 0% a 100% di larghezza (e viceversa).")]
    [SerializeField] private float transitionDuration = 0.5f;

    [Tooltip("Usa un easing morbido (SmoothStep) invece di una transizione lineare.")]
    [SerializeField] private bool useSmoothEasing = true;

    private VisualElement _panelElement;
    private float _currentProgress;
    private float _targetProgress;
    private bool _panelInitialized;

    private void Awake()
    {
        if (grabInteractable == null)
            grabInteractable = GetComponent<XRGrabInteractable>();

        if (uiDocument == null)
            uiDocument = GetComponentInChildren<UIDocument>(true);
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnReleased);
        }

        _panelInitialized = false;
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnReleased);
        }
    }

    private void Start()
    {
        bool isAlreadyGrabbed = grabInteractable != null && grabInteractable.isSelected;
        _targetProgress = isAlreadyGrabbed ? 1f : 0f;
        _currentProgress = _targetProgress;

        TryInitializePanel();
    }

    private void Update()
    {
        if (!_panelInitialized && !TryInitializePanel())
            return;

        if (Mathf.Approximately(_currentProgress, _targetProgress))
            return;

        float step = transitionDuration > 0f
            ? Time.deltaTime / transitionDuration
            : 1f;

        _currentProgress = Mathf.MoveTowards(_currentProgress, _targetProgress, step);
        ApplyPanelWidth(_currentProgress);
    }

    private bool TryInitializePanel()
    {
        if (uiDocument == null)
            uiDocument = GetComponentInChildren<UIDocument>(true);

        if (uiDocument == null || uiDocument.rootVisualElement == null)
            return false;

        VisualElement root = uiDocument.rootVisualElement;
        _panelElement = !string.IsNullOrEmpty(panelElementName)
            ? root.Q<VisualElement>(panelElementName)
            : null;

        if (_panelElement == null)
            _panelElement = root;

        _panelElement.style.overflow = Overflow.Hidden;
        _panelInitialized = true;

        ApplyPanelWidth(_currentProgress);
        return true;
    }

    private void ApplyPanelWidth(float progress)
    {
        if (_panelElement == null)
            return;

        float eased = useSmoothEasing
            ? Mathf.SmoothStep(0f, 1f, progress)
            : progress;

        if (eased <= 0.0001f)
        {
            _panelElement.style.width = new StyleLength(new Length(0f, LengthUnit.Percent));
            _panelElement.style.visibility = Visibility.Hidden;
            _panelElement.style.display = DisplayStyle.None;
            return;
        }

        _panelElement.style.display = DisplayStyle.Flex;
        _panelElement.style.visibility = Visibility.Visible;
        _panelElement.style.width = new StyleLength(new Length(eased * 100f, LengthUnit.Percent));
    }

    private void OnGrabbed(SelectEnterEventArgs _)
    {
        _targetProgress = 1f;
    }

    private void OnReleased(SelectExitEventArgs _)
    {
        _targetProgress = 0f;
    }
}
