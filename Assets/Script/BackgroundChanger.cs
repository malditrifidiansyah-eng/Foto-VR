
using UnityEngine;

public class BackgroundChanger : MonoBehaviour
{
    [Header("Mesh Background")]
    public Renderer backdropRenderer;

    [Header("Nomor Element Material")]
    public int materialIndex = 0;

    [Header("Pilihan Material")]
    public Material backgroundPutih;
    public Material backgroundHitam;
    public Material backgroundCream;

    public void GantiPutih()
    {
        GantiMaterial(backgroundPutih);
    }

    public void GantiHitam()
    {
        GantiMaterial(backgroundHitam);
    }

    public void GantiCream()
    {
        GantiMaterial(backgroundCream);
    }

    private void GantiMaterial(Material materialBaru)
    {
        if (backdropRenderer == null || materialBaru == null)
        {
            Debug.LogWarning("Renderer atau Material belum diisi!");
            return;
        }

        Material[] materials = backdropRenderer.materials;

        if (materialIndex < 0 ||
            materialIndex >= materials.Length)
        {
            Debug.LogError("Material Index tidak valid!");
            return;
        }

        materials[materialIndex] = materialBaru;
        backdropRenderer.materials = materials;

        Debug.Log("Background berhasil diganti!");
    }
}
