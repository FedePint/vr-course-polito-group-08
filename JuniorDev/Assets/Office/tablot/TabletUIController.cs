using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class TabletUIController : MonoBehaviour
{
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

    [Header("Configurazione Parametri Mondo")]
    [SerializeField] private WorldParameterConfig parameter1 = new WorldParameterConfig
    {
        title = "Parametro 1",
        description = "Modifica il primo parametro del mondo di gioco.",
        unit = "",
        minValue = 0f,
        maxValue = 10f,
        defaultValue = 5f,
        valueFormat = "F2"
    };

    [SerializeField] private WorldParameterConfig parameter2 = new WorldParameterConfig
    {
        title = "Parametro 2",
        description = "Modifica il secondo parametro del mondo di gioco.",
        unit = "",
        minValue = 0f,
        maxValue = 10f,
        defaultValue = 5f,
        valueFormat = "F2"
    };

    [SerializeField] private WorldParameterConfig parameter3 = new WorldParameterConfig
    {
        title = "Parametro 3",
        description = "Modifica il terzo parametro del mondo di gioco.",
        unit = "",
        minValue = 0f,
        maxValue = 10f,
        defaultValue = 5f,
        valueFormat = "F2"
    };

    [Header("Eventi Slider (Parametri Mondo)")]
    public UnityEvent<float> onSlider1Changed;
    public UnityEvent<float> onSlider2Changed;
    public UnityEvent<float> onSlider3Changed;

    public float Slider1Value => _slider1 != null ? _slider1.value : parameter1.defaultValue;
    public float Slider2Value => _slider2 != null ? _slider2.value : parameter2.defaultValue;
    public float Slider3Value => _slider3 != null ? _slider3.value : parameter3.defaultValue;

    private UIDocument _uiDocument;

    private VisualElement _pageHome;
    private VisualElement _pageTools;

    private Button _btnNavHome;
    private Button _btnNavTools;
    private Button _btnOpenTools;
    private Button _btnResetSliders;

    private Label _lblHomeSummary;

    private Slider _slider1;
    private Slider _slider2;
    private Slider _slider3;

    private Label _lblSlider1Value;
    private Label _lblSlider2Value;
    private Label _lblSlider3Value;

    private void Awake()
    {
        _uiDocument = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        if (_uiDocument == null)
            _uiDocument = GetComponent<UIDocument>();

        var root = _uiDocument != null ? _uiDocument.rootVisualElement : null;
        if (root == null) return;

        _pageHome = root.Q<VisualElement>("page-home");
        _pageTools = root.Q<VisualElement>("page-tools");

        _btnNavHome = root.Q<Button>("btn-nav-home");
        _btnNavTools = root.Q<Button>("btn-nav-tools");
        _btnOpenTools = root.Q<Button>("btn-open-tools");
        _btnResetSliders = root.Q<Button>("btn-reset-sliders");
        _lblHomeSummary = root.Q<Label>("lbl-home-summary");

        if (_btnNavHome != null) _btnNavHome.clicked += ShowHome;
        if (_btnNavTools != null) _btnNavTools.clicked += ShowTools;
        if (_btnOpenTools != null) _btnOpenTools.clicked += ShowTools;
        if (_btnResetSliders != null) _btnResetSliders.clicked += ResetAllSliders;

        _slider1 = SetupSlider(root, 1, parameter1, out _lblSlider1Value);
        _slider2 = SetupSlider(root, 2, parameter2, out _lblSlider2Value);
        _slider3 = SetupSlider(root, 3, parameter3, out _lblSlider3Value);

        if (_slider1 != null) _slider1.RegisterValueChangedCallback(OnSlider1ValueChanged);
        if (_slider2 != null) _slider2.RegisterValueChangedCallback(OnSlider2ValueChanged);
        if (_slider3 != null) _slider3.RegisterValueChangedCallback(OnSlider3ValueChanged);

        UpdateHomeSummary();
        ShowHome();
    }

    private void OnDisable()
    {
        if (_btnNavHome != null) _btnNavHome.clicked -= ShowHome;
        if (_btnNavTools != null) _btnNavTools.clicked -= ShowTools;
        if (_btnOpenTools != null) _btnOpenTools.clicked -= ShowTools;
        if (_btnResetSliders != null) _btnResetSliders.clicked -= ResetAllSliders;

        if (_slider1 != null) _slider1.UnregisterValueChangedCallback(OnSlider1ValueChanged);
        if (_slider2 != null) _slider2.UnregisterValueChangedCallback(OnSlider2ValueChanged);
        if (_slider3 != null) _slider3.UnregisterValueChangedCallback(OnSlider3ValueChanged);
    }

    public void ShowHome()
    {
        SetActivePage(_pageHome, _pageTools, _btnNavHome, _btnNavTools);
    }

    public void ShowTools()
    {
        SetActivePage(_pageTools, _pageHome, _btnNavTools, _btnNavHome);
    }

    public void ResetAllSliders()
    {
        if (_slider1 != null) _slider1.value = Mathf.Clamp(parameter1.defaultValue, parameter1.minValue, parameter1.maxValue);
        if (_slider2 != null) _slider2.value = Mathf.Clamp(parameter2.defaultValue, parameter2.minValue, parameter2.maxValue);
        if (_slider3 != null) _slider3.value = Mathf.Clamp(parameter3.defaultValue, parameter3.minValue, parameter3.maxValue);
    }

    private Slider SetupSlider(VisualElement root, int index, WorldParameterConfig config, out Label valueLabel)
    {
        var titleLabel = root.Q<Label>($"lbl-slider-{index}-title");
        var descLabel = root.Q<Label>($"lbl-slider-{index}-desc");
        var minLabel = root.Q<Label>($"lbl-slider-{index}-min");
        var maxLabel = root.Q<Label>($"lbl-slider-{index}-max");
        valueLabel = root.Q<Label>($"lbl-slider-{index}-value");

        if (titleLabel != null && !string.IsNullOrEmpty(config.title))
            titleLabel.text = config.title;

        if (descLabel != null && !string.IsNullOrEmpty(config.description))
            descLabel.text = config.description;

        var format = string.IsNullOrEmpty(config.valueFormat) ? "F2" : config.valueFormat;
        if (minLabel != null) minLabel.text = FormatValue(config.minValue, format, config.unit);
        if (maxLabel != null) maxLabel.text = FormatValue(config.maxValue, format, config.unit);

        var slider = root.Q<Slider>($"slider-param-{index}");
        if (slider != null)
        {
            slider.lowValue = config.minValue;
            slider.highValue = config.maxValue;
            var initialValue = Mathf.Clamp(config.defaultValue, config.minValue, config.maxValue);
            slider.SetValueWithoutNotify(initialValue);

            if (valueLabel != null)
                valueLabel.text = FormatValue(initialValue, format, config.unit);
        }

        return slider;
    }

    private void OnSlider1ValueChanged(ChangeEvent<float> evt)
    {
        UpdateValueLabel(_lblSlider1Value, evt.newValue, parameter1);
        UpdateHomeSummary();
        onSlider1Changed?.Invoke(evt.newValue);
    }

    private void OnSlider2ValueChanged(ChangeEvent<float> evt)
    {
        UpdateValueLabel(_lblSlider2Value, evt.newValue, parameter2);
        UpdateHomeSummary();
        onSlider2Changed?.Invoke(evt.newValue);
    }

    private void OnSlider3ValueChanged(ChangeEvent<float> evt)
    {
        UpdateValueLabel(_lblSlider3Value, evt.newValue, parameter3);
        UpdateHomeSummary();
        onSlider3Changed?.Invoke(evt.newValue);
    }

    private static void UpdateValueLabel(Label label, float value, WorldParameterConfig config)
    {
        if (label == null) return;
        var format = string.IsNullOrEmpty(config.valueFormat) ? "F2" : config.valueFormat;
        label.text = FormatValue(value, format, config.unit);
    }

    private static string FormatValue(float value, string format, string unit)
    {
        return string.IsNullOrEmpty(unit)
            ? value.ToString(format)
            : $"{value.ToString(format)} {unit}";
    }

    private void UpdateHomeSummary()
    {
        if (_lblHomeSummary == null) return;
        _lblHomeSummary.text = $"{parameter1.title}: {Slider1Value:F1} | {parameter2.title}: {Slider2Value:F1} | {parameter3.title}: {Slider3Value:F1}";
    }

    private static void SetActivePage(
        VisualElement pageToShow,
        VisualElement pageToHide,
        Button activeNavBtn,
        Button inactiveNavBtn)
    {
        pageToShow?.RemoveFromClassList("hidden");
        pageToHide?.AddToClassList("hidden");

        activeNavBtn?.AddToClassList("active");
        inactiveNavBtn?.RemoveFromClassList("active");
    }
}
