
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System;
using System.IO;

public class KameraFotoVR : MonoBehaviour
{
    [Header("Komponen Kamera")]
    public Camera lensaFoto;
    public XRGrabInteractable grab;
    public Renderer layarLCD;
    public RenderTexture previewTexture;

    [Header("Pengaturan")]
    public bool aktifkanKeyboard = true;

    [Header("ISO")]
    [Range(100, 3200)]
    public int iso = 400;

    [Header("Shutter Speed (detik)")]
    [Range(0.001f, 0.033333f)]
    public float shutterSpeed = 1f / 125f;

    [Header("Aperture")]
    [Range(1.8f, 16f)]
    public float aperture = 2.8f;

    private Material materialLCD;
    private Texture2D fotoTerakhir;

    private bool tampilFoto = false;
    private bool mintaFoto = false;
    private bool siap = false;

    void Awake()
    {
        if (grab == null)
        {
            grab = GetComponent<XRGrabInteractable>();
        }
    }

    void OnEnable()
    {
        if (grab != null)
        {
            grab.activated.AddListener(TekanTrigger);
        }
    }

    void OnDisable()
    {
        if (grab != null)
        {
            grab.activated.RemoveListener(TekanTrigger);
        }
    }

    void Start()
    {
        if (lensaFoto == null ||
            layarLCD == null ||
            previewTexture == null)
        {
            Debug.LogError(
                "Referensi KameraFotoVR belum lengkap!"
            );

            enabled = false;
            return;
        }

        // Lensa tidak menggantikan POV XR
        lensaFoto.enabled = false;

        lensaFoto.stereoTargetEye =
            StereoTargetEyeMask.None;

        // Output kamera ke Render Texture
        lensaFoto.targetTexture = previewTexture;

        // Material LCD
        materialLCD = layarLCD.material;

        TampilkanTekstur(previewTexture);

        siap = true;

        Debug.Log("Kamera VR siap digunakan.");
    }

    void Update()
    {
        if (!siap)
            return;

        if (aktifkanKeyboard &&
            Keyboard.current != null &&
            Keyboard.current.pKey.wasPressedThisFrame)
        {
            ProsesShutter();
        }
    }

    void LateUpdate()
    {
        if (!siap || tampilFoto)
            return;

        // Live Preview
        lensaFoto.Render();

        if (mintaFoto)
        {
            mintaFoto = false;
            AmbilDanSimpanFoto();
        }
    }

    void TekanTrigger(ActivateEventArgs args)
    {
        ProsesShutter();
    }

    public void ProsesShutter()
    {
        if (!siap)
            return;

        if (tampilFoto)
        {
            KembaliKePreview();
        }
        else
        {
            mintaFoto = true;
        }
    }

    // ==========================
    // PENGATURAN KAMERA
    // ==========================

    public void AturISO(float nilai)
    {
        iso = Mathf.Clamp(
            Mathf.RoundToInt(nilai),
            100,
            3200
        );
    }

    public void AturShutter(float penyebut)
    {
        // Contoh: nilai 125 = 1/125 detik
        shutterSpeed = 1f / Mathf.Clamp(
            penyebut,
            30f,
            1000f
        );
    }

    public void AturAperture(float nilai)
    {
        aperture = Mathf.Clamp(
            nilai,
            1.8f,
            16f
        );
    }

    float HitungExposure()
    {
        // Referensi normal:
        // ISO 400, 1/125 detik, f/2.8

        float exposure =
            (iso / 400f) *
            (shutterSpeed / (1f / 125f)) *
            Mathf.Pow(2.8f / aperture, 2f);

        return Mathf.Clamp(
            exposure,
            0.1f,
            5f
        );
    }

    void TerapkanExposure(Texture2D foto)
    {
        Color[] pixels = foto.GetPixels();

        float exposure = HitungExposure();

        for (int i = 0; i < pixels.Length; i++)
        {
            Color c = pixels[i];

            c.r = Mathf.Clamp01(c.r * exposure);
            c.g = Mathf.Clamp01(c.g * exposure);
            c.b = Mathf.Clamp01(c.b * exposure);

            pixels[i] = c;
        }

        foto.SetPixels(pixels);
        foto.Apply();
    }

    // ==========================
    // MENGAMBIL DAN SIMPAN FOTO
    // ==========================

    void AmbilDanSimpanFoto()
    {
        RenderTexture sebelumnya =
            RenderTexture.active;

        Texture2D foto = null;

        try
        {
            RenderTexture.active = previewTexture;

            foto = new Texture2D(
                previewTexture.width,
                previewTexture.height,
                TextureFormat.RGB24,
                false
            );

            foto.ReadPixels(
                new Rect(
                    0,
                    0,
                    previewTexture.width,
                    previewTexture.height
                ),
                0,
                0
            );

            foto.Apply();

            // Terapkan ISO, Shutter, Aperture
            TerapkanExposure(foto);
        }
        finally
        {
            RenderTexture.active = sebelumnya;
        }

        if (fotoTerakhir != null)
        {
            Destroy(fotoTerakhir);
        }

        fotoTerakhir = foto;

        // Folder penyimpanan
        string folder = Path.Combine(
            Application.persistentDataPath,
            "FotoVR"
        );

        Directory.CreateDirectory(folder);

        string namaFile =
            "Foto_" +
            DateTime.Now.ToString(
                "yyyyMMdd_HHmmss_fff"
            ) +
            ".png";

        string lokasi = Path.Combine(
            folder,
            namaFile
        );

        File.WriteAllBytes(
            lokasi,
            foto.EncodeToPNG()
        );

        // Tampilkan hasil foto
        tampilFoto = true;

        TampilkanTekstur(fotoTerakhir);

        Debug.Log(
            "Foto berhasil disimpan: " + lokasi
        );

        Debug.Log(
            "ISO: " + iso +
            " | Shutter: 1/" +
            Mathf.RoundToInt(1f / shutterSpeed) +
            " | Aperture: f/" +
            aperture.ToString("0.0")
        );
    }

    void KembaliKePreview()
    {
        tampilFoto = false;

        TampilkanTekstur(previewTexture);

        Debug.Log(
            "Kamera kembali ke Live Preview."
        );
    }

    void TampilkanTekstur(Texture tekstur)
    {
        if (materialLCD == null)
            return;

        if (materialLCD.HasProperty("_BaseMap"))
        {
            materialLCD.SetTexture(
                "_BaseMap",
                tekstur
            );
        }
        else
        {
            materialLCD.mainTexture = tekstur;
        }
    }

    void OnDestroy()
    {
        if (fotoTerakhir != null)
        {
            Destroy(fotoTerakhir);
        }

        if (materialLCD != null)
        {
            Destroy(materialLCD);
        }
    }
}
