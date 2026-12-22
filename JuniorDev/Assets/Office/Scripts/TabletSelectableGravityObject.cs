using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Rende un GameObject selezionabile in VR (solo tramite controller destro, in modalità toggle ON/OFF).
/// Quando selezionato:
/// - Mostra un outline intorno all'oggetto (compatibile con URP e VR Single-Pass).
/// - Invia il parametro Gravità a TabletUIController per visualizzarlo e modificarlo tramite slider sul tablet.
/// - Applica in tempo reale la gravità modificata al Rigidbody dell'oggetto.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class TabletSelectableGravityObject : MonoBehaviour
{
    private const string OutlineShaderName = "Custom/URP/SelectionOutline";
    private const string OutlineChildPrefix = "__SelectionOutline_";

    private static readonly int OutlineColorProp = Shader.PropertyToID("_OutlineColor");
    private static readonly int OutlineWidthProp = Shader.PropertyToID("_OutlineWidth");

    /// <summary>Oggetto attualmente selezionato sul tablet (uno solo alla volta).</summary>
    private static TabletSelectableGravityObject _currentlySelected;

    [Header("Riferimenti")]
    [Tooltip("Riferimento al TabletUIController in scena. Se vuoto, viene cercato automaticamente.")]
    [SerializeField] private TabletUIController tabletUIController;

    [Tooltip("Componente XR interactable usato per intercettare la selezione VR. Se vuoto, usa o aggiunge XRSimpleInteractable.")]
    [SerializeField] private XRBaseInteractable xrInteractable;

    [Tooltip("Se vero, apre automaticamente la scheda Tools del tablet quando l'oggetto viene selezionato.")]
    [SerializeField] private bool switchToToolsTabOnSelect = true;

    [Header("Info Oggetto sul Tablet")]
    [Tooltip("Nome mostrato sul tablet. Se vuoto, usa il nome del GameObject.")]
    [SerializeField] private string elementDisplayName = "";

    [Tooltip("Stato opzionale mostrato nel pill del tablet (es. ACTIVE, ANOMALY).")]
    [SerializeField] private string elementStatus = "SELECTED";

    [Tooltip("Icona opzionale mostrata sul tablet.")]
    [SerializeField] private Sprite elementIcon;

    [Tooltip("Lista opzionale di bug/anomalie mostrati sul tablet.")]
    [SerializeField] private string[] detectedBugs;

    [Header("Parametro Gravità")]
    [SerializeField] private string gravityTitle = "Gravity Scale";
    [SerializeField] private string gravityDescription = "Adjust vertical gravity multiplier for this object.";
    [SerializeField] private string gravityUnit = "g";
    [SerializeField] private float minGravityScale = 0f;
    [SerializeField] private float maxGravityScale = 2f;
    [SerializeField] private float defaultGravityScale = 1f;
    [SerializeField] private float initialGravityScale = 1f;
    [SerializeField] private string valueFormat = "F2";

    [Header("Aspetto Outline")]
    [Tooltip("Materiale opzionale per l'outline. Se vuoto, viene creato automaticamente con lo shader Custom/URP/SelectionOutline.")]
    [SerializeField] private Material customOutlineMaterial;

    [SerializeField] private Color outlineColor = new Color(0f, 0.9f, 1f, 1f);

    [Range(0.001f, 0.1f)]
    [SerializeField] private float outlineWidth = 0.015f;

    [Tooltip("Include anche i MeshRenderer / SkinnedMeshRenderer nei figli dell'oggetto.")]
    [SerializeField] private bool includeChildRenderers = true;

    public bool IsSelected => _isSelected;
    public float CurrentGravityScale => _currentGravityScale;

    private Rigidbody _rigidbody;
    private bool _initialUseGravity;
    private float _currentGravityScale;
    private bool _isSelected;

    private Material _runtimeOutlineMaterial;
    private readonly List<GameObject> _outlineObjects = new List<GameObject>();
    private readonly List<Mesh> _runtimeOutlineMeshes = new List<Mesh>();
    private bool _outlineBuilt;

    private void Reset()
    {
        if (GetComponent<XRBaseInteractable>() == null)
            xrInteractable = gameObject.AddComponent<XRSimpleInteractable>();
    }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _initialUseGravity = _rigidbody.useGravity;

        // Disabilita la gravità standard del Rigidbody per applicare il moltiplicatore personalizzato in FixedUpdate
        _rigidbody.useGravity = false;
        _currentGravityScale = Mathf.Clamp(initialGravityScale, minGravityScale, maxGravityScale);

        if (xrInteractable == null)
            xrInteractable = GetComponent<XRBaseInteractable>();

        if (xrInteractable == null)
            xrInteractable = gameObject.AddComponent<XRSimpleInteractable>();

        ResolveTabletController();
        BuildOutlineObjects();
        SetOutlineActive(false);
    }

    private void OnEnable()
    {
        if (_rigidbody != null)
            _rigidbody.useGravity = false;

        if (xrInteractable != null)
            xrInteractable.selectEntered.AddListener(OnSelectEntered);
    }

    private void OnDisable()
    {
        if (xrInteractable != null)
            xrInteractable.selectEntered.RemoveListener(OnSelectEntered);

        if (_isSelected)
            Deselect(notifyTablet: true);

        if (_rigidbody != null)
            _rigidbody.useGravity = _initialUseGravity;
    }

    private void OnDestroy()
    {
        if (_currentlySelected == this)
            _currentlySelected = null;

        CleanupOutlineResources();
    }

    private void FixedUpdate()
    {
        if (_rigidbody == null || _rigidbody.isKinematic)
            return;

        if (Mathf.Abs(_currentGravityScale) > 0.0001f)
            _rigidbody.AddForce(Physics.gravity * _currentGravityScale, ForceMode.Acceleration);
    }

    private void OnValidate()
    {
        if (maxGravityScale < minGravityScale)
            maxGravityScale = minGravityScale;

        defaultGravityScale = Mathf.Clamp(defaultGravityScale, minGravityScale, maxGravityScale);
        initialGravityScale = Mathf.Clamp(initialGravityScale, minGravityScale, maxGravityScale);

        if (Application.isPlaying)
            UpdateOutlineMaterialProperties();
    }

    /// <summary>
    /// Attiva o disattiva la selezione dell'oggetto (modalità toggle ON/OFF).
    /// </summary>
    public void ToggleSelection()
    {
        if (_isSelected)
            Deselect(notifyTablet: true);
        else
            Select();
    }

    /// <summary>
    /// Seleziona questo oggetto, mostra l'outline e invia il parametro gravità al tablet.
    /// </summary>
    public void Select()
    {
        if (_isSelected)
            return;

        // Deseleziona eventuale altro oggetto attualmente attivo sul tablet
        if (_currentlySelected != null && _currentlySelected != this)
            _currentlySelected.Deselect(notifyTablet: false);

        _currentlySelected = this;
        _isSelected = true;

        if (!_outlineBuilt)
            BuildOutlineObjects();

        UpdateOutlineMaterialProperties();
        SetOutlineActive(true);
        SendParametersToTablet();
    }

    /// <summary>
    /// Deseleziona questo oggetto, nasconde l'outline e (se richiesto) pulisce il tablet.
    /// </summary>
    public void Deselect(bool notifyTablet = true)
    {
        if (!_isSelected)
            return;

        _isSelected = false;
        SetOutlineActive(false);

        if (_currentlySelected == this)
            _currentlySelected = null;

        if (notifyTablet)
        {
            ResolveTabletController();
            if (tabletUIController != null)
                tabletUIController.ClearSelectedElement();
        }
    }

    /// <summary>
    /// Applica il nuovo valore di gravità ricevuto dallo slider del tablet.
    /// </summary>
    public void ApplyGravityScale(float newGravityScale)
    {
        _currentGravityScale = Mathf.Clamp(newGravityScale, minGravityScale, maxGravityScale);

        if (_rigidbody != null && !_rigidbody.isKinematic)
            _rigidbody.WakeUp();
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (!IsRightControllerInteractor(args.interactorObject))
            return;

        ToggleSelection();
    }

    private static bool IsRightControllerInteractor(IXRInteractor interactor)
    {
        if (interactor == null)
            return false;

        if (interactor.handedness == InteractorHandedness.Right)
            return true;

        if (interactor.handedness == InteractorHandedness.Left)
            return false;

        // Fallback se handedness non è configurato sull'interactor: controlla il nome nella gerarchia
        Transform current = interactor.transform;
        while (current != null)
        {
            string lowerName = current.name.ToLowerInvariant();
            if (lowerName.Contains("left"))
                return false;
            if (lowerName.Contains("right"))
                return true;

            current = current.parent;
        }

        return false;
    }

    private void SendParametersToTablet()
    {
        ResolveTabletController();
        if (tabletUIController == null)
        {
            Debug.LogWarning($"[{nameof(TabletSelectableGravityObject)}] Nessun {nameof(TabletUIController)} trovato in scena.", this);
            return;
        }

        var gravityParameter = new TabletUIController.InspectorParameter
        {
            title = gravityTitle,
            description = gravityDescription,
            unit = gravityUnit,
            minValue = minGravityScale,
            maxValue = maxGravityScale,
            defaultValue = defaultGravityScale,
            currentValue = _currentGravityScale,
            valueFormat = valueFormat,
            onValueChanged = ApplyGravityScale
        };

        var parameters = new List<TabletUIController.InspectorParameter> { gravityParameter };
        string displayName = string.IsNullOrWhiteSpace(elementDisplayName) ? gameObject.name : elementDisplayName;

        tabletUIController.SetSelectedElement(
            displayName,
            parameters,
            elementIcon,
            elementStatus,
            detectedBugs,
            switchToToolsTabOnSelect
        );
    }

    private void ResolveTabletController()
    {
        if (tabletUIController != null)
            return;

        tabletUIController = FindFirstObjectByType<TabletUIController>(FindObjectsInactive.Include);
    }

    private void BuildOutlineObjects()
    {
        if (_outlineBuilt)
            return;

        Material outlineMat = GetOrCreateOutlineMaterial();
        if (outlineMat == null)
            return;

        // MeshRenderer statici
        MeshFilter[] meshFilters = includeChildRenderers
            ? GetComponentsInChildren<MeshFilter>(true)
            : GetComponents<MeshFilter>();

        for (int i = 0; i < meshFilters.Length; i++)
        {
            MeshFilter mf = meshFilters[i];
            if (mf == null || mf.sharedMesh == null || mf.gameObject.name.StartsWith(OutlineChildPrefix))
                continue;

            MeshRenderer sourceRenderer = mf.GetComponent<MeshRenderer>();
            if (sourceRenderer == null)
                continue;

            GameObject outlineObj = new GameObject($"{OutlineChildPrefix}{mf.gameObject.name}");
            outlineObj.transform.SetParent(mf.transform, false);
            outlineObj.transform.localPosition = Vector3.zero;
            outlineObj.transform.localRotation = Quaternion.identity;
            outlineObj.transform.localScale = Vector3.one;
            outlineObj.layer = mf.gameObject.layer;

            MeshFilter outlineMf = outlineObj.AddComponent<MeshFilter>();
            Mesh smoothedMesh = CreateSmoothedOutlineMesh(mf.sharedMesh);
            if (smoothedMesh != null)
            {
                outlineMf.sharedMesh = smoothedMesh;
                _runtimeOutlineMeshes.Add(smoothedMesh);
            }
            else
            {
                outlineMf.sharedMesh = mf.sharedMesh;
            }

            MeshRenderer outlineMr = outlineObj.AddComponent<MeshRenderer>();
            outlineMr.shadowCastingMode = ShadowCastingMode.Off;
            outlineMr.receiveShadows = false;
            outlineMr.lightProbeUsage = LightProbeUsage.Off;
            outlineMr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            outlineMr.sharedMaterials = CreateOutlineMaterialArray(outlineMat, mf.sharedMesh.subMeshCount);

            outlineObj.SetActive(false);
            _outlineObjects.Add(outlineObj);
        }

        // SkinnedMeshRenderer (personaggi / mesh animate)
        SkinnedMeshRenderer[] skinnedRenderers = includeChildRenderers
            ? GetComponentsInChildren<SkinnedMeshRenderer>(true)
            : GetComponents<SkinnedMeshRenderer>();

        for (int i = 0; i < skinnedRenderers.Length; i++)
        {
            SkinnedMeshRenderer smr = skinnedRenderers[i];
            if (smr == null || smr.sharedMesh == null || smr.gameObject.name.StartsWith(OutlineChildPrefix))
                continue;

            GameObject outlineObj = new GameObject($"{OutlineChildPrefix}{smr.gameObject.name}");
            outlineObj.transform.SetParent(smr.transform, false);
            outlineObj.transform.localPosition = Vector3.zero;
            outlineObj.transform.localRotation = Quaternion.identity;
            outlineObj.transform.localScale = Vector3.one;
            outlineObj.layer = smr.gameObject.layer;

            SkinnedMeshRenderer outlineSmr = outlineObj.AddComponent<SkinnedMeshRenderer>();
            outlineSmr.sharedMesh = smr.sharedMesh;
            outlineSmr.bones = smr.bones;
            outlineSmr.rootBone = smr.rootBone;
            outlineSmr.localBounds = smr.localBounds;
            outlineSmr.updateWhenOffscreen = smr.updateWhenOffscreen;
            outlineSmr.shadowCastingMode = ShadowCastingMode.Off;
            outlineSmr.receiveShadows = false;
            outlineSmr.lightProbeUsage = LightProbeUsage.Off;
            outlineSmr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            outlineSmr.sharedMaterials = CreateOutlineMaterialArray(outlineMat, smr.sharedMesh.subMeshCount);

            outlineObj.SetActive(false);
            _outlineObjects.Add(outlineObj);
        }

        _outlineBuilt = true;
    }

    private Material GetOrCreateOutlineMaterial()
    {
        if (_runtimeOutlineMaterial != null)
            return _runtimeOutlineMaterial;

        if (customOutlineMaterial != null)
        {
            _runtimeOutlineMaterial = new Material(customOutlineMaterial);
        }
        else
        {
            Shader shader = Shader.Find(OutlineShaderName);
            if (shader == null)
            {
                Debug.LogWarning($"[{nameof(TabletSelectableGravityObject)}] Shader '{OutlineShaderName}' non trovato. Assicurati che SelectionOutlineURP.shader sia nel progetto.", this);
                return null;
            }

            _runtimeOutlineMaterial = new Material(shader);
        }

        UpdateOutlineMaterialProperties();
        return _runtimeOutlineMaterial;
    }

    private void UpdateOutlineMaterialProperties()
    {
        if (_runtimeOutlineMaterial == null)
            return;

        if (_runtimeOutlineMaterial.HasProperty(OutlineColorProp))
            _runtimeOutlineMaterial.SetColor(OutlineColorProp, outlineColor);

        if (_runtimeOutlineMaterial.HasProperty(OutlineWidthProp))
            _runtimeOutlineMaterial.SetFloat(OutlineWidthProp, outlineWidth);
    }

    private void SetOutlineActive(bool active)
    {
        for (int i = 0; i < _outlineObjects.Count; i++)
        {
            if (_outlineObjects[i] != null)
                _outlineObjects[i].SetActive(active);
        }
    }

    private static Material[] CreateOutlineMaterialArray(Material mat, int subMeshCount)
    {
        int count = Mathf.Max(1, subMeshCount);
        var materials = new Material[count];
        for (int i = 0; i < count; i++)
            materials[i] = mat;

        return materials;
    }

    /// <summary>
    /// Crea una copia della mesh con normali mediate per posizione così anche oggetti spigolosi
    /// (come cubi) abbiano un outline continuo senza fessure agli spigoli.
    /// Restituisce null se la mesh sorgente non è leggibile (Read/Write disattivo).
    /// </summary>
    private static Mesh CreateSmoothedOutlineMesh(Mesh sourceMesh)
    {
        if (sourceMesh == null || !sourceMesh.isReadable)
            return null;

        Vector3[] vertices = sourceMesh.vertices;
        Vector3[] normals = sourceMesh.normals;
        if (vertices == null || vertices.Length == 0 || normals == null || normals.Length != vertices.Length)
            return null;

        var averagedNormals = new Dictionary<Vector3Int, Vector3>(vertices.Length);
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3Int key = QuantizePosition(vertices[i]);
            if (averagedNormals.TryGetValue(key, out Vector3 sum))
                averagedNormals[key] = sum + normals[i];
            else
                averagedNormals[key] = normals[i];
        }

        var smoothNormals = new Vector3[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3Int key = QuantizePosition(vertices[i]);
            Vector3 n = averagedNormals[key];
            smoothNormals[i] = n.sqrMagnitude > 0.00001f ? n.normalized : normals[i];
        }

        Mesh outlineMesh = Instantiate(sourceMesh);
        outlineMesh.name = $"{sourceMesh.name}_Outline";
        outlineMesh.normals = smoothNormals;
        return outlineMesh;
    }

    private static Vector3Int QuantizePosition(Vector3 p)
    {
        const float precision = 10000f;
        return new Vector3Int(
            Mathf.RoundToInt(p.x * precision),
            Mathf.RoundToInt(p.y * precision),
            Mathf.RoundToInt(p.z * precision)
        );
    }

    private void CleanupOutlineResources()
    {
        for (int i = 0; i < _outlineObjects.Count; i++)
        {
            if (_outlineObjects[i] != null)
                Destroy(_outlineObjects[i]);
        }
        _outlineObjects.Clear();

        for (int i = 0; i < _runtimeOutlineMeshes.Count; i++)
        {
            if (_runtimeOutlineMeshes[i] != null)
                Destroy(_runtimeOutlineMeshes[i]);
        }
        _runtimeOutlineMeshes.Clear();

        if (_runtimeOutlineMaterial != null)
        {
            Destroy(_runtimeOutlineMaterial);
            _runtimeOutlineMaterial = null;
        }

        _outlineBuilt = false;
    }
}
