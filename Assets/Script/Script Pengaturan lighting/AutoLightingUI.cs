
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit.UI;

public class AutoLightingUI : MonoBehaviour
{
    [Header("Lampu")]
    public Light targetLight;

    [Header("Posisi Panel")]
    public Vector3 panelPosition =
        new Vector3(0.45f, 1.3f, 0.25f);

    public Vector3 panelRotation = Vector3.zero;

    [Header("Ukuran Panel")]
    public float panelScale = 0.002f;
    public float panelWidth = 700f;
    public float panelHeight = 520f;

    [Header("Pengaturan Cahaya")]
    public float maxIntensity = 100f;
    public float minKelvin = 2700f;
    public float maxKelvin = 7000f;

    private Slider intensitySlider;
    private Slider temperatureSlider;

    private Text intensityValue;
    private Text temperatureValue;

    private Font uiFont;

    void Start()
    {
        if (targetLight == null)
            targetLight =
                GetComponentInChildren<Light>(true);

        if (targetLight == null)
        {
            Debug.LogError(
                "Komponen Light tidak ditemukan!"
            );
            return;
        }

        uiFont = Font.CreateDynamicFontFromOSFont(
            "Arial", 40
        );

        targetLight.useColorTemperature = true;

        CreateUI();
        SetupEventSystem();
    }

    void SetupEventSystem()
    {
        if (EventSystem.current != null)
            return;

        GameObject obj =
            new GameObject("XR EventSystem");

        obj.AddComponent<EventSystem>();
        obj.AddComponent<XRUIInputModule>();
    }

    void CreateUI()
    {
        // Mencegah Canvas ganda
        if (transform.Find("Lighting Control Canvas")
            != null)
            return;

        GameObject canvasObj =
            new GameObject(
                "Lighting Control Canvas",
                typeof(RectTransform)
            );

        canvasObj.transform.SetParent(
            transform, false
        );

        Canvas canvas =
            canvasObj.AddComponent<Canvas>();

        canvas.renderMode =
            RenderMode.WorldSpace;

        canvas.sortingOrder = 20;

        canvasObj.AddComponent<
            TrackedDeviceGraphicRaycaster
        >();

        RectTransform canvasRect =
            canvasObj.GetComponent<RectTransform>();

        canvasRect.sizeDelta =
            new Vector2(panelWidth, panelHeight);

        canvasRect.localPosition =
            panelPosition;

        canvasRect.localEulerAngles =
            panelRotation;

        canvasRect.localScale =
            Vector3.one * panelScale;

        // Background
        GameObject panel = CreateImage(
            "Background",
            canvasObj.transform,
            new Color(
                0.035f, 0.055f, 0.09f, 0.97f
            )
        );

        RectTransform panelRect =
            panel.GetComponent<RectTransform>();

        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // Judul
        CreateText(
            "LIGHTING CONTROL",
            panel.transform,
            new Vector2(0, 205),
            new Vector2(640, 65),
            38,
            Color.white
        );

        // Label intensitas
        CreateText(
            "INTENSITY",
            panel.transform,
            new Vector2(-185, 115),
            new Vector2(270, 50),
            28,
            Color.white
        );

        intensityValue = CreateText(
            "0.0",
            panel.transform,
            new Vector2(220, 115),
            new Vector2(170, 50),
            32,
            new Color(0.3f, 0.8f, 1f)
        );

        // Slider intensitas
        intensitySlider = CreateSlider(
            "Intensity Slider",
            panel.transform,
            new Vector2(0, 45),
            0,
            maxIntensity,
            targetLight.intensity,
            new Color(0.25f, 0.65f, 1f)
        );

        // Label suhu
        CreateText(
            "COLOR TEMPERATURE",
            panel.transform,
            new Vector2(-120, -55),
            new Vector2(400, 50),
            28,
            Color.white
        );

        temperatureValue = CreateText(
            "5600 K",
            panel.transform,
            new Vector2(230, -55),
            new Vector2(170, 50),
            30,
            new Color(1f, 0.75f, 0.4f)
        );

        // Slider suhu
        temperatureSlider = CreateSlider(
            "Temperature Slider",
            panel.transform,
            new Vector2(0, -125),
            minKelvin,
            maxKelvin,
            targetLight.colorTemperature,
            new Color(1f, 0.65f, 0.3f)
        );

        CreateText(
            "WARM                              COOL",
            panel.transform,
            new Vector2(0, -205),
            new Vector2(580, 45),
            24,
            new Color(0.75f, 0.8f, 0.85f)
        );

        intensitySlider.onValueChanged.AddListener(
            SetIntensity
        );

        temperatureSlider.onValueChanged.AddListener(
            SetTemperature
        );

        UpdateLabels();
    }

    GameObject CreateImage(
        string name,
        Transform parent,
        Color color)
    {
        GameObject obj = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Image)
        );

        obj.transform.SetParent(parent, false);

        Image img = obj.GetComponent<Image>();
        img.color = color;

        return obj;
    }

    Text CreateText(
        string content,
        Transform parent,
        Vector2 position,
        Vector2 size,
        int fontSize,
        Color color)
    {
        GameObject obj = new GameObject(
            "Text",
            typeof(RectTransform),
            typeof(Text)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text txt = obj.GetComponent<Text>();

        txt.font = uiFont;
        txt.fontSize = fontSize;
        txt.color = color;
        txt.text = content;
        txt.alignment =
            TextAnchor.MiddleCenter;

        txt.raycastTarget = false;

        return txt;
    }

    Slider CreateSlider(
        string name,
        Transform parent,
        Vector2 position,
        float min,
        float max,
        float initial,
        Color fillColor)
    {
        GameObject sliderObj = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Slider)
        );

        sliderObj.transform.SetParent(
            parent, false
        );

        RectTransform rect =
            sliderObj.GetComponent<RectTransform>();

        rect.sizeDelta =
            new Vector2(560, 65);

        rect.anchoredPosition =
            position;

        Slider slider =
            sliderObj.GetComponent<Slider>();

        // Background slider
        GameObject background = CreateImage(
            "Background",
            sliderObj.transform,
            new Color(0.17f, 0.21f, 0.29f)
        );

        RectTransform bgRect =
            background.GetComponent<RectTransform>();

        bgRect.anchorMin =
            new Vector2(0, 0.35f);

        bgRect.anchorMax =
            new Vector2(1, 0.65f);

        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        // Fill Area
        GameObject fillArea = new GameObject(
            "Fill Area",
            typeof(RectTransform)
        );

        fillArea.transform.SetParent(
            sliderObj.transform, false
        );

        RectTransform fillAreaRect =
            fillArea.GetComponent<RectTransform>();

        fillAreaRect.anchorMin =
            new Vector2(0, 0.35f);

        fillAreaRect.anchorMax =
            new Vector2(1, 0.65f);

        fillAreaRect.offsetMin =
            new Vector2(15, 0);

        fillAreaRect.offsetMax =
            new Vector2(-15, 0);

        // Fill
        GameObject fill = CreateImage(
            "Fill",
            fillArea.transform,
            fillColor
        );

        RectTransform fillRect =
            fill.GetComponent<RectTransform>();

        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        // Handle Area
        GameObject handleArea = new GameObject(
            "Handle Area",
            typeof(RectTransform)
        );

        handleArea.transform.SetParent(
            sliderObj.transform, false
        );

        RectTransform handleAreaRect =
            handleArea.GetComponent<RectTransform>();

        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;

        handleAreaRect.offsetMin =
            new Vector2(20, 0);

        handleAreaRect.offsetMax =
            new Vector2(-20, 0);

        // Handle besar untuk VR
        GameObject handle = CreateImage(
            "Handle",
            handleArea.transform,
            Color.white
        );

        RectTransform handleRect =
            handle.GetComponent<RectTransform>();

        handleRect.sizeDelta =
            new Vector2(42, 55);

        slider.fillRect = fillRect;
        slider.handleRect = handleRect;

        slider.targetGraphic =
            handle.GetComponent<Image>();

        slider.direction =
            Slider.Direction.LeftToRight;

        slider.minValue = min;
        slider.maxValue = max;

        slider.SetValueWithoutNotify(
            Mathf.Clamp(initial, min, max)
        );

        return slider;
    }

    public void SetIntensity(float value)
    {
        if (targetLight == null)
            return;

        targetLight.intensity = value;

        UpdateLabels();
    }

    public void SetTemperature(float value)
    {
        if (targetLight == null)
            return;

        targetLight.useColorTemperature = true;
        targetLight.colorTemperature = value;

        UpdateLabels();
    }

    void UpdateLabels()
    {
        if (targetLight == null)
            return;

        if (intensityValue != null)
        {
            intensityValue.text =
                targetLight.intensity.ToString("F1");
        }

        if (temperatureValue != null)
        {
            temperatureValue.text =
                targetLight.colorTemperature.ToString("F0")
                + " K";
        }
    }
}
