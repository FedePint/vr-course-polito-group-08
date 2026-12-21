using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Mantiene il tablot sempre a portata di mano in VR, posizionandolo in basso a sinistra
/// rispetto allo sguardo e alla posizione del giocatore, con un leggero movimento di levitazione.
/// Si mette automaticamente in pausa quando il tablot viene afferrato tramite XRGrabInteractable.
/// </summary>
public class TabletFollowPlayer : MonoBehaviour
{
    [Header("Riferimenti")]
    [Tooltip("Camera / testa del giocatore VR. Se vuoto, usa automaticamente Camera.main.")]
    [SerializeField] private Transform playerHead;

    [Tooltip("Opzionale: se vuoto, cerca automaticamente XRGrabInteractable sullo stesso GameObject.")]
    [SerializeField] private XRGrabInteractable grabInteractable;

    [Header("Posizionamento rispetto allo sguardo")]
    [Tooltip("Offset rispetto alla testa (X negativo = sinistra, Y negativo = in basso, Z positivo = davanti).")]
    [SerializeField] private Vector3 offset = new Vector3(-0.42f, -0.25f, 0.80f);

    [Tooltip("Se disattivo (consigliato in VR), segue solo la rotazione orizzontale (yaw) così puoi guardare in basso verso il tablot senza che si sposti.")]
    [SerializeField] private bool followVerticalGaze = false;

    [Tooltip("Distanza minima di spostamento del giocatore per aggiornare la posizione target (0 = aggiornamento continuo).")]
    [SerializeField] private float positionDeadzone = 0.03f;

    [Tooltip("Angolo minimo (in gradi) di rotazione dello sguardo prima che il tablot si riposizioni (evita che scappi quando lo guardi per afferrarlo).")]
    [SerializeField] private float gazeDeadzoneAngle = 15f;

    [Header("Fluidità movimento")]
    [Tooltip("Tempo di smorzamento per raggiungere la posizione target (valori più bassi = più reattivo).")]
    [SerializeField] private float positionSmoothTime = 0.12f;

    [Tooltip("Velocità di rotazione fluida verso il giocatore.")]
    [SerializeField] private float rotationSmoothSpeed = 10f;

    [Tooltip("Se attivo, il tablot ruota per guardare verso la testa del giocatore.")]
    [SerializeField] private bool facePlayer = true;

    [Tooltip("Correzione rotazione (gradi) per allineare il davanti del tablot verso il giocatore.")]
    [SerializeField] private Vector3 rotationOffsetEuler = new Vector3(0f, -90f, 0f);

    [Header("Levitazione")]
    [SerializeField] private bool enableLevitation = true;

    [Tooltip("Ampiezza del movimento su e giù (in metri).")]
    [SerializeField] private float levitationAmplitude = 0.025f;

    [Tooltip("Frequenza dell'oscillazione (cicli al secondo).")]
    [SerializeField] private float levitationFrequency = 0.5f;

    [Header("Interazione (Presa)")]
    [Tooltip("Ritardo (in secondi) dopo il rilascio prima che il tablot torni a seguire il giocatore.")]
    [SerializeField] private float resumeDelayAfterRelease = 0.25f;

    [Tooltip("Posiziona subito il tablot accanto al giocatore all'avvio.")]
    [SerializeField] private bool snapOnStart = true;

    private Rigidbody _rigidbody;
    private bool _isGrabbed;
    private float _resumeTimer;

    private Vector3 _lastAnchorHeadPos;
    private Vector3 _lastAnchorForward;
    private Vector3 _targetBasePosition;
    private Vector3 _currentBasePosition;
    private Vector3 _positionVelocity;
    private bool _anchorInitialized;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();

        if (grabInteractable == null)
            grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnReleased);
        }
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
        ResolvePlayerHead();

        if (playerHead != null)
        {
            if (playerHead != null)
            UpdateAnchor(forceUpdate: true);
            _currentBasePosition = snapOnStart ? _targetBasePosition : transform.position;

            if (snapOnStart)
            {
                transform.position = _currentBasePosition;
                if (facePlayer)
                    transform.rotation = ComputeTargetRotation(_currentBasePosition);
            }
        }
        else
        {
            _currentBasePosition = transform.position;
        }
    }

    private void LateUpdate()
    {
        if (_isGrabbed)
            return;

        if (_rigidbody != null && !_rigidbody.isKinematic)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        if (_resumeTimer > 0f)
        {
            _resumeTimer -= Time.deltaTime;
            _currentBasePosition = transform.position;
            return;
        }

        if (playerHead == null)
        {
            ResolvePlayerHead();
            if (playerHead == null)
                return;
        }

        UpdateAnchor(forceUpdate: !_anchorInitialized);

        // Movimento fluido verso la posizione base (in basso a sinistra dello sguardo)
        _currentBasePosition = Vector3.SmoothDamp(
            _currentBasePosition,
            _targetBasePosition,
            ref _positionVelocity,
            positionSmoothTime
        );

        // Movimento continuo di levitazione verticale
        Vector3 finalPosition = _currentBasePosition;
        if (enableLevitation && levitationAmplitude > 0f)
        {
            float bobOffset = Mathf.Sin(Time.time * levitationFrequency * Mathf.PI * 2f) * levitationAmplitude;
            finalPosition.y += bobOffset;
        }

        transform.position = finalPosition;

        if (facePlayer)
        {
            Quaternion targetRotation = ComputeTargetRotation(finalPosition);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                1f - Mathf.Exp(-rotationSmoothSpeed * Time.deltaTime)
            );
        }
    }

    /// <summary>
    /// Forza l'aggiornamento immediato del punto target in basso a sinistra dello sguardo attuale.
    /// </summary>
    public void RecenterTarget()
    {
        ResolvePlayerHead();
        if (playerHead == null)
            return;

        if (playerHead != null)
            UpdateAnchor(forceUpdate: true);
    }

    private void ResolvePlayerHead()
    {
        if (playerHead != null)
            return;

        if (Camera.main != null)
            playerHead = Camera.main.transform;
    }

    private void UpdateAnchor(bool forceUpdate)
    {
        Vector3 headPos = playerHead.position;
        Vector3 gazeForward = GetGazeForward();

        bool positionMoved = !_anchorInitialized ||
                             Vector3.Distance(headPos, _lastAnchorHeadPos) >= positionDeadzone;

        bool gazeTurned = !_anchorInitialized ||
                          Vector3.Angle(_lastAnchorForward, gazeForward) >= gazeDeadzoneAngle;

        if (forceUpdate || positionMoved || gazeTurned)
        {
            _lastAnchorHeadPos = headPos;
            _lastAnchorForward = gazeForward;
            _anchorInitialized = true;

            Vector3 gazeRight = Vector3.Cross(Vector3.up, gazeForward).normalized;
            if (gazeRight.sqrMagnitude < 0.0001f)
                gazeRight = playerHead.right;

            Vector3 gazeUp = followVerticalGaze
                ? Vector3.Cross(gazeForward, gazeRight).normalized
                : Vector3.up;

            _targetBasePosition = headPos
                + gazeRight * offset.x
                + gazeUp * offset.y
                + gazeForward * offset.z;
        }
    }

    private Vector3 GetGazeForward()
    {
        if (followVerticalGaze)
            return playerHead.forward.normalized;

        Vector3 flatForward = Vector3.ProjectOnPlane(playerHead.forward, Vector3.up);
        if (flatForward.sqrMagnitude < 0.0001f)
            flatForward = Vector3.ProjectOnPlane(playerHead.up, Vector3.up);

        return flatForward.normalized;
    }

    private Quaternion ComputeTargetRotation(Vector3 fromPosition)
    {
        Vector3 dirToHead = playerHead.position - fromPosition;
        if (!followVerticalGaze)
            dirToHead.y = 0f;

        if (dirToHead.sqrMagnitude < 0.0001f)
            return transform.rotation;

        return Quaternion.LookRotation(dirToHead.normalized, Vector3.up) * Quaternion.Euler(rotationOffsetEuler);
    }

    private void OnGrabbed(SelectEnterEventArgs _)
    {
        _isGrabbed = true;
        _positionVelocity = Vector3.zero;
    }

    private void OnReleased(SelectExitEventArgs _)
    {
        _isGrabbed = false;
        _resumeTimer = resumeDelayAfterRelease;
        _currentBasePosition = transform.position;
        _positionVelocity = Vector3.zero;

        if (_rigidbody != null && !_rigidbody.isKinematic)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        if (playerHead != null)
            UpdateAnchor(forceUpdate: true);
    }
}
