
using UnityEngine;

public class TesPreviewKamera : MonoBehaviour
{
    public Camera lensaFoto;
    public RenderTexture previewTexture;
    public Renderer layarLCD;

    private Material materialLCD;

    void Start()
    {
        if (lensaFoto == null ||
            previewTexture == null ||
            layarLCD == null)
        {
            Debug.LogError("Referensi preview belum lengkap!");
            enabled = false;
            return;
        }

        lensaFoto.enabled = false;
        lensaFoto.targetTexture = previewTexture;
        lensaFoto.stereoTargetEye = StereoTargetEyeMask.None;

        materialLCD = layarLCD.material;
        materialLCD.SetTexture("_BaseMap", previewTexture);

        Debug.Log("Tes Live Preview dimulai.");
    }

    void LateUpdate()
    {
        if (lensaFoto != null)
        {
            lensaFoto.Render();
        }
    }
}
