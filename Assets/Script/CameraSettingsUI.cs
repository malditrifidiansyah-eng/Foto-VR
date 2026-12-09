
using UnityEngine;
using TMPro;

public class CameraSettingsUI : MonoBehaviour
{
    [Header("Text Pengaturan Kamera")]
    public TMP_Text textISO;
    public TMP_Text textShutter;
    public TMP_Text textAperture;

    public void UpdateISO(float nilai)
    {
        if (textISO != null)
            textISO.text = Mathf.RoundToInt(nilai).ToString();
    }

    public void UpdateShutter(float nilai)
    {
        if (textShutter != null)
            textShutter.text = "1/" +
                Mathf.RoundToInt(nilai) + " s";
    }

    public void UpdateAperture(float nilai)
    {
        if (textAperture != null)
            textAperture.text = "f/" +
                nilai.ToString("0.0");
    }
}
