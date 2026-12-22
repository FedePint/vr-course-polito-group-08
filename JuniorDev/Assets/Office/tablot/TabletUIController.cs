using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(UIDocument))]
public class TabletUIController : MonoBehaviour
{
    /// <summary>
    /// Descrive un singolo parametro modificabile in tempo reale tramite slider nella scheda Tools.
    /// Qualsiasi script esterno può crearne una lista e passarla a SetSelectedElement(...) o SetSelectedParameters(...).
    /// </summary>
    [Serializable]
    public class InspectorParameter
    {
        public string title = "Parameter";
        public string description = "";
        public string unit = "";
        public float minValue = 0f;
        public float maxValue = 1f;
        public float defaultValue = 0.5f;
        public float currentValue = 0.5f;
        public string valueFormat = "F2";

        /// <summary>Callback C# invocata in tempo reale ad ogni movimento dello slider.</summary>
        public Action<float> onValueChanged;

        /// <summary>UnityEvent opzionale invocato in tempo reale ad ogni movimento dello slider.</summary>
        public UnityEvent<float> onValueChangedEvent;
    }

    [Serializable]
    public struct WorldParameterConfig
    {
        public string title;
        public string description;
        public string unit;
        public float minValue;
        public float maxValue;
        public float defaultValue;
        public string valueFormat;
    }

    [Header("Test / Preview Opzionale all'avvio")]
    [Tooltip("Se falso (default), all'avvio nessun oggetto è selezionato e Tools mostra 'Select an object to view parameters'. Se vero, carica un esempio di test usando i parametri qui sotto.")]
    [SerializeField] private bool previewSampleOnStart = false;
    [SerializeField] private string sampleElementName = "TOAD";
    [SerializeField] private string sampleElementStatus = "STRUGGLING";
    [SerializeField] private Sprite sampleElementIcon;
    [SerializeField] private string[] sampleDetectedBugs =
    {
        "ERR_01 // GRAVITY DRIFT",
        "ERR_02 // SPEED TOO LOW",
        "ERR_03 // SCALE DESYNC"
    };

    [Header("Configurazione Parametri Default / Fallback")]
    [SerializeField] private WorldParameterConfig parameter1 = new WorldParameterConfig
    {
        title = "Gravity Scale",
        description = "Adjust vertical gravity multiplier.",
        unit = "",
        minValue = 0f,
        maxValue = 2f,
        defaultValue = 0.25f,
        valueFormat = "F2"
    };

    [SerializeField] private WorldParameterConfig parameter2 = new WorldParameterConfig
    {
        title = "Movement Speed",
        description = "Control horizontal walk and run velocity.",
        unit = "",
        minValue = 0f,
        maxValue = 10f,
        defaultValue = 1.2f,
        valueFormat = "F2"
    };

    [SerializeField] private WorldParameterConfig parameter3 = new WorldParameterConfig
    {
        title = "Character Scale",
        description = "Set uniform mesh scale factor in the scene.",
        unit = "",
        minValue = 0.5f,
        maxValue = 2f,
        defaultValue = 1.65f,
        valueFormat = "F2"
    };

    [Header("Eventi Slider Fallback")]
    public UnityEvent<float> onSlider1Changed;
    public UnityEvent<float> onSlider2Changed;
    public UnityEvent<float> onSlider3Changed;

    public bool HasSelectedElement => _hasSelectedElement;
    public string SelectedElementName => _selectedElementName;
    public IReadOnlyList<InspectorParameter> ActiveParameters => _activeParameters;

    private UIDocument _uiDocument;

    // Pages
    private VisualElement _pageHome;
    private VisualElement _pageTools;

    // Tools substates
    private VisualElement _toolsEmptyState;
    private VisualElement _toolsSelectedState;
    private VisualElement _elementPreviewIcon;
    private Label _lblElementName;
    private VisualElement _elementStatusPill;
    private Label _lblElementStatus;
    private VisualElement _elementBugsGroup;
    private Label _lblBugsHeader;
    private VisualElement _bugsRow;
    private VisualElement _slidersContainer;

    // Home labels & buttons
    private Button _btnNavHome;
    private Button _btnNavTools;
    private Button _btnOpenTools;
    private Button _btnResetSliders;
    private Button _btnQuickPower;
    private Button _btnQuickAudio;
    private Button _btnQuickPause;
    private Label _lblHomeParamCount;
    private Label _lblHomeSummary;

    private bool _isAudioMuted;
    private bool _isPaused;
    private bool _isUiBound;

    // Dynamic selection state
    private bool _hasSelectedElement;
    private string _selectedElementName = "";
    private string _selectedElementStatus = "";
    private Sprite _selectedElementIcon;
    private StyleBackground _defaultPreviewIconBg;
    private bool _capturedDefaultIcon;
    private readonly List<string> _activeBugs = new List<string>();
    private readonly List<InspectorParameter> _activeParameters = new List<InspectorParameter>();
    private readonly List<ActiveSliderEntry> _sliderEntries = new List<ActiveSliderEntry>();

    private class ActiveSliderEntry
    {
        public InspectorParameter Parameter;
        public Slider Slider;
        public Label ValueBadge;
        public VisualElement FillBar;
        public EventCallback<ChangeEvent<float>> Callback;
    }

    private void Awake()
    {
        _uiDocument = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        TryBindUI();
    }

    private void Start()
    {
        if (!_isUiBound)
            TryBindUI();
    }

    private void TryBindUI()
    {
        if (_uiDocument == null)
            _uiDocument = GetComponent<UIDocument>();

        var root = _uiDocument != null ? _uiDocument.rootVisualElement : null;
        if (root == null)
            return;

        UnbindButtons();

        _pageHome = root.Q<VisualElement>("page-home");
        _pageTools = root.Q<VisualElement>("page-tools");

        _toolsEmptyState = root.Q<VisualElement>("tools-empty-state");
        _toolsSelectedState = root.Q<VisualElement>("tools-selected-state");
        _elementPreviewIcon = root.Q<VisualElement>("element-preview-icon");
        _lblElementName = root.Q<Label>("lbl-element-name");
        _elementStatusPill = root.Q<VisualElement>("element-status-pill");
        _lblElementStatus = root.Q<Label>("lbl-element-status");
        _elementBugsGroup = root.Q<VisualElement>("element-bugs-group");
        _lblBugsHeader = root.Q<Label>("lbl-bugs-header");
        _bugsRow = root.Q<VisualElement>("bugs-row");
        _slidersContainer = root.Q<VisualElement>("sliders-container");

        if (_elementPreviewIcon != null && !_capturedDefaultIcon)
        {
            _defaultPreviewIconBg = _elementPreviewIcon.resolvedStyle.backgroundImage;
            _capturedDefaultIcon = true;
        }

        _btnNavHome = root.Q<Button>("btn-nav-home");
        _btnNavTools = root.Q<Button>("btn-nav-tools");
        _btnOpenTools = root.Q<Button>("btn-open-tools");
        _btnResetSliders = root.Q<Button>("btn-reset-sliders");
        _btnQuickPower = root.Q<Button>("btn-quick-power");
        _btnQuickAudio = root.Q<Button>("btn-quick-audio");
        _btnQuickPause = root.Q<Button>("btn-quick-pause");

        _lblHomeParamCount = root.Q<Label>("lbl-home-param-count");
        _lblHomeSummary = root.Q<Label>("lbl-home-summary");

        if (_btnNavHome != null) _btnNavHome.clicked += ShowHome;
        if (_btnNavTools != null) _btnNavTools.clicked += ShowTools;
        if (_btnOpenTools != null) _btnOpenTools.clicked += ShowTools;
        if (_btnResetSliders != null) _btnResetSliders.clicked += ResetAllSliders;
        if (_btnQuickPower != null) _btnQuickPower.SetEnabled(false);
        if (_btnQuickAudio != null) _btnQuickAudio.clicked += ToggleAudio;
        if (_btnQuickPause != null) _btnQuickPause.clicked += TogglePause;

        _isUiBound = true;
        UpdateQuickControlLabels();

        if (!_hasSelectedElement && previewSampleOnStart)
        {
            LoadSamplePreview();
        }
        else
        {
            RefreshToolsView();
            UpdateHomeSummary();
        }

        ShowHome();
    }

    private void OnDisable()
    {
        UnbindButtons();
        UnregisterDynamicSliders();
        _isUiBound = false;
    }

    private void UnbindButtons()
    {
        if (_btnNavHome != null) _btnNavHome.clicked -= ShowHome;
        if (_btnNavTools != null) _btnNavTools.clicked -= ShowTools;
        if (_btnOpenTools != null) _btnOpenTools.clicked -= ShowTools;
        if (_btnResetSliders != null) _btnResetSliders.clicked -= ResetAllSliders;
        if (_btnQuickAudio != null) _btnQuickAudio.clicked -= ToggleAudio;
        if (_btnQuickPause != null) _btnQuickPause.clicked -= TogglePause;
    }

    /// <summary>
    /// Passa alla UI i parametri dell'oggetto attualmente selezionato in scena.
    /// Genera dinamicamente uno slider per ogni parametro che aggiorna il valore in tempo reale.
    /// </summary>
    public void SetSelectedElement(
        string elementName,
        IList<InspectorParameter> parameters,
        Sprite icon = null,
        string status = "",
        IList<string> detectedBugs = null,
        bool switchToToolsTab = false)
    {
        _hasSelectedElement = true;
        _selectedElementName = string.IsNullOrWhiteSpace(elementName) ? "SELECTED OBJECT" : elementName.ToUpperInvariant();
        _selectedElementStatus = status ?? "";
        _selectedElementIcon = icon;

        _activeBugs.Clear();
        if (detectedBugs != null)
        {
            for (int i = 0; i < detectedBugs.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(detectedBugs[i]))
                    _activeBugs.Add(detectedBugs[i]);
            }
        }

        _activeParameters.Clear();
        if (parameters != null)
        {
            for (int i = 0; i < parameters.Count; i++)
            {
                if (parameters[i] != null)
                    _activeParameters.Add(parameters[i]);
            }
        }

        RefreshToolsView();
        UpdateHomeSummary();

        if (switchToToolsTab)
            ShowTools();
    }

    /// <summary>
    /// Overload rapido per passare direttamente solo la lista di parametri (e opzionalmente il nome dell'oggetto).
    /// </summary>
    public void SetSelectedParameters(IList<InspectorParameter> parameters, string elementName = "SELECTED OBJECT", bool switchToToolsTab = false)
    {
        SetSelectedElement(elementName, parameters, null, "", null, switchToToolsTab);
    }

    /// <summary>
    /// Deseleziona l'elemento corrente: la scheda Tools torna a mostrare "Select an object to view parameters".
    /// </summary>
    public void ClearSelectedElement()
    {
        _hasSelectedElement = false;
        _selectedElementName = "";
        _selectedElementStatus = "";
        _selectedElementIcon = null;
        _activeBugs.Clear();
        _activeParameters.Clear();

        RefreshToolsView();
        UpdateHomeSummary();
    }

    public void ShowHome()
    {
        SetActivePage(_pageHome, _pageTools, _btnNavHome, _btnNavTools);
    }

    public void ShowTools()
    {
        RefreshToolsView();
        SetActivePage(_pageTools, _pageHome, _btnNavTools, _btnNavHome);
    }

    private void OnValidate()
    {
        if (!Application.isPlaying || _uiDocument == null || _uiDocument.rootVisualElement == null)
            return;

        if (previewSampleOnStart && !_hasSelectedElement)
            LoadSamplePreview();
        else if (!previewSampleOnStart && _hasSelectedElement)
            ClearSelectedElement();
    }

    public void ResetAllSliders()
    {
        for (int i = 0; i < _sliderEntries.Count; i++)
        {
            var entry = _sliderEntries[i];
            if (entry.Slider == null || entry.Parameter == null) continue;
            float clamped = Mathf.Clamp(entry.Parameter.defaultValue, entry.Parameter.minValue, entry.Parameter.maxValue);
            entry.Slider.value = clamped;
        }
    }

    public void ToggleAudio()
    {
        _isAudioMuted = !_isAudioMuted;
        AudioListener.pause = _isAudioMuted;
        UpdateQuickControlLabels();
    }

    public void TogglePause()
    {
        _isPaused = !_isPaused;
        Time.timeScale = _isPaused ? 0f : 1f;
        UpdateQuickControlLabels();
    }

    private void RefreshToolsView()
    {
        if (_toolsEmptyState == null || _toolsSelectedState == null)
            return;

        if (!_hasSelectedElement)
        {
            _toolsEmptyState.RemoveFromClassList("hidden");
            _toolsEmptyState.style.display = DisplayStyle.Flex;
            _toolsSelectedState.AddToClassList("hidden");
            _toolsSelectedState.style.display = DisplayStyle.None;
            ClearDynamicSliders();
            return;
        }

        _toolsEmptyState.AddToClassList("hidden");
        _toolsEmptyState.style.display = DisplayStyle.None;
        _toolsSelectedState.RemoveFromClassList("hidden");
        _toolsSelectedState.style.display = DisplayStyle.Flex;

        // Header: Nome & Icona
        if (_lblElementName != null)
            _lblElementName.text = _selectedElementName;

        if (_elementPreviewIcon != null)
        {
            if (_selectedElementIcon != null)
                _elementPreviewIcon.style.backgroundImage = new StyleBackground(_selectedElementIcon);
            else
                _elementPreviewIcon.style.backgroundImage = StyleKeyword.Null; // usa default_element_icon.png da USS
        }

        // Header: Status Pill
        if (_elementStatusPill != null)
        {
            bool showStatus = !string.IsNullOrWhiteSpace(_selectedElementStatus);
            _elementStatusPill.EnableInClassList("hidden", !showStatus);
            if (showStatus && _lblElementStatus != null)
                _lblElementStatus.text = _selectedElementStatus.ToUpperInvariant();
        }

        // Header: Detected Bugs
        if (_elementBugsGroup != null && _bugsRow != null)
        {
            _bugsRow.Clear();
            bool showBugs = _activeBugs.Count > 0;
            _elementBugsGroup.EnableInClassList("hidden", !showBugs);

            if (showBugs)
            {
                if (_lblBugsHeader != null)
                    _lblBugsHeader.text = $"// DETECTED BUGS ({_activeBugs.Count})";

                for (int i = 0; i < _activeBugs.Count; i++)
                {
                    var tag = new Label(_activeBugs[i]);
                    tag.AddToClassList("bug-tag");
                    _bugsRow.Add(tag);
                }
            }
        }

        RebuildDynamicSliders();
    }

    private void RebuildDynamicSliders()
    {
        ClearDynamicSliders();
        if (_slidersContainer == null) return;

        for (int i = 0; i < _activeParameters.Count; i++)
        {
            var param = _activeParameters[i];
            bool isLast = (i == _activeParameters.Count - 1);
            BuildSliderCard(param, i, isLast);
        }
    }

    private void BuildSliderCard(InspectorParameter param, int index, bool isLast)
    {
        string format = string.IsNullOrEmpty(param.valueFormat) ? "F2" : param.valueFormat;
        float min = param.minValue;
        float max = Mathf.Approximately(param.maxValue, min) ? min + 1f : param.maxValue;
        float initial = Mathf.Clamp(param.currentValue, Mathf.Min(min, max), Mathf.Max(min, max));
        param.currentValue = initial;

        var card = new VisualElement { name = $"slider-card-{index + 1}" };
        card.AddToClassList("slider-card");
        if (isLast) card.AddToClassList("slider-card-last");

        // Card Header (Title + Desc + Value Badge)
        var header = new VisualElement();
        header.AddToClassList("slider-card-header");

        var info = new VisualElement();
        info.AddToClassList("slider-info");

        var titleLbl = new Label(string.IsNullOrEmpty(param.title) ? $"Parameter {index + 1}" : param.title);
        titleLbl.AddToClassList("slider-title");
        info.Add(titleLbl);

        if (!string.IsNullOrEmpty(param.description))
        {
            var descLbl = new Label(param.description);
            descLbl.AddToClassList("slider-desc");
            info.Add(descLbl);
        }

        var valueBadge = new Label(FormatValue(initial, format, param.unit));
        valueBadge.AddToClassList("slider-value-badge");

        header.Add(info);
        header.Add(valueBadge);
        card.Add(header);

        // Polygonal 2D Slider with real-time cyan fill bar
        var slider = new Slider(min, max)
        {
            name = $"slider-param-{index + 1}",
            value = initial
        };
        slider.AddToClassList("dev-slider");

        VisualElement fillBar = null;
        var tracker = slider.Q<VisualElement>("unity-tracker");
        if (tracker != null)
        {
            fillBar = new VisualElement { pickingMode = PickingMode.Ignore };
            fillBar.AddToClassList("slider-fill-bar");
            tracker.Add(fillBar);
            UpdateFillBarWidth(fillBar, initial, min, max);
        }

        card.Add(slider);

        // Bounds (min / max)
        var bounds = new VisualElement();
        bounds.AddToClassList("slider-bounds");

        var minLbl = new Label(FormatValue(min, format, param.unit));
        minLbl.AddToClassList("slider-bound-label");
        var maxLbl = new Label(FormatValue(max, format, param.unit));
        maxLbl.AddToClassList("slider-bound-label");

        bounds.Add(minLbl);
        bounds.Add(maxLbl);
        card.Add(bounds);

        var entry = new ActiveSliderEntry
        {
            Parameter = param,
            Slider = slider,
            ValueBadge = valueBadge,
            FillBar = fillBar
        };

        entry.Callback = evt =>
        {
            float val = evt.newValue;
            param.currentValue = val;
            valueBadge.text = FormatValue(val, format, param.unit);
            UpdateFillBarWidth(fillBar, val, min, max);
            UpdateHomeSummary();

            param.onValueChanged?.Invoke(val);
            param.onValueChangedEvent?.Invoke(val);
        };

        slider.RegisterValueChangedCallback(entry.Callback);
        _sliderEntries.Add(entry);
        _slidersContainer.Add(card);
    }

    private static void UpdateFillBarWidth(VisualElement fillBar, float value, float min, float max)
    {
        if (fillBar == null) return;
        float pct = Mathf.InverseLerp(min, max, value);
        fillBar.style.width = Length.Percent(Mathf.Clamp01(pct) * 100f);
    }

    private void ClearDynamicSliders()
    {
        UnregisterDynamicSliders();
        _sliderEntries.Clear();
        _slidersContainer?.Clear();
    }

    private void UnregisterDynamicSliders()
    {
        for (int i = 0; i < _sliderEntries.Count; i++)
        {
            var entry = _sliderEntries[i];
            if (entry.Slider != null && entry.Callback != null)
                entry.Slider.UnregisterValueChangedCallback(entry.Callback);
        }
    }

    private void LoadSamplePreview()
    {
        var sampleParams = new List<InspectorParameter>
        {
            FromConfig(parameter1, onSlider1Changed),
            FromConfig(parameter2, onSlider2Changed),
            FromConfig(parameter3, onSlider3Changed)
        };

        SetSelectedElement(
            sampleElementName,
            sampleParams,
            sampleElementIcon,
            sampleElementStatus,
            sampleDetectedBugs,
            false);
    }

    private static InspectorParameter FromConfig(WorldParameterConfig cfg, UnityEvent<float> unityEvt)
    {
        return new InspectorParameter
        {
            title = cfg.title,
            description = cfg.description,
            unit = cfg.unit,
            minValue = cfg.minValue,
            maxValue = cfg.maxValue,
            defaultValue = cfg.defaultValue,
            currentValue = cfg.defaultValue,
            valueFormat = cfg.valueFormat,
            onValueChangedEvent = unityEvt
        };
    }

    private void UpdateQuickControlLabels()
    {
        if (_btnQuickAudio != null)
            _btnQuickAudio.text = _isAudioMuted ? "SOUND: OFF" : "SOUND: ON";

        if (_btnQuickPause != null)
            _btnQuickPause.text = _isPaused ? "RESUME" : "PAUSE";
    }

    private void UpdateHomeSummary()
    {
        if (_lblHomeParamCount != null)
        {
            int count = _hasSelectedElement ? _activeParameters.Count : 0;
            _lblHomeParamCount.text = count == 1 ? "1 PARAMETER" : $"{count} PARAMETERS";
        }

        if (_lblHomeSummary != null)
        {
            if (!_hasSelectedElement)
            {
                _lblHomeSummary.text = "Select an object in scene";
            }
            else if (_activeParameters.Count == 0)
            {
                _lblHomeSummary.text = $"{_selectedElementName} — No editable parameters";
            }
            else
            {
                _lblHomeSummary.text = $"Target: {_selectedElementName} — Ready for calibration";
            }
        }
    }

    private static string FormatValue(float value, string format, string unit)
    {
        return string.IsNullOrEmpty(unit)
            ? value.ToString(format)
            : $"{value.ToString(format)} {unit}";
    }

    private static void SetActivePage(
        VisualElement pageToShow,
        VisualElement pageToHide,
        Button activeNavBtn,
        Button inactiveNavBtn)
    {
        if (pageToShow != null)
        {
            pageToShow.RemoveFromClassList("hidden");
            pageToShow.style.display = DisplayStyle.Flex;
        }

        if (pageToHide != null)
        {
            pageToHide.AddToClassList("hidden");
            pageToHide.style.display = DisplayStyle.None;
        }

        activeNavBtn?.AddToClassList("active");
        inactiveNavBtn?.RemoveFromClassList("active");
    }
}
