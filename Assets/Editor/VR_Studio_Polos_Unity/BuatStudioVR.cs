#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

public static class BuatStudioVR
{
    [MenuItem("Tools/VR Studio/Buat Ruangan Foto Putih")]
    public static void BuatRuangan()
    {
        const float lebar = 8f;
        const float panjang = 8f;
        const float tinggi = 3.5f;
        const float tebal = 0.15f;

        var root = new GameObject("VR Photo Studio - Putih Polos");
        Undo.RegisterCreatedObjectUndo(root, "Buat VR Photo Studio");

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var putih = new Material(shader) { name = "Studio - Putih Matte" };
        putih.color = new Color(0.91f, 0.91f, 0.91f, 1f);
        if (!AssetDatabase.IsValidFolder("Assets/VRPhotoStudio")) AssetDatabase.CreateFolder("Assets", "VRPhotoStudio");
        string path = AssetDatabase.GenerateUniqueAssetPath("Assets/VRPhotoStudio/Studio_Putih_Matte.mat");
        AssetDatabase.CreateAsset(putih, path);

        BuatKubus("Lantai", root.transform, new Vector3(0f, -tebal / 2f, 0f), new Vector3(lebar, tebal, panjang), putih);
        BuatKubus("Plafon", root.transform, new Vector3(0f, tinggi + tebal / 2f, 0f), new Vector3(lebar, tebal, panjang), putih);
        BuatKubus("Dinding Kiri", root.transform, new Vector3(-lebar / 2f - tebal / 2f, tinggi / 2f, 0f), new Vector3(tebal, tinggi, panjang + tebal * 2f), putih);
        BuatKubus("Dinding Kanan", root.transform, new Vector3(lebar / 2f + tebal / 2f, tinggi / 2f, 0f), new Vector3(tebal, tinggi, panjang + tebal * 2f), putih);
        BuatKubus("Dinding Depan", root.transform, new Vector3(0f, tinggi / 2f, panjang / 2f + tebal / 2f), new Vector3(lebar, tinggi, tebal), putih);
        BuatKubus("Dinding Belakang", root.transform, new Vector3(0f, tinggi / 2f, -panjang / 2f - tebal / 2f), new Vector3(lebar, tinggi, tebal), putih);

        var lampu = new GameObject("Lampu Redup - Point Light");
        lampu.transform.SetParent(root.transform, false);
        lampu.transform.localPosition = new Vector3(0f, 3.1f, 0f);
        var light = lampu.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.94f, 0.86f);
        light.intensity = 0.45f;
        light.range = 12f;
        light.shadows = LightShadows.Soft;
        light.renderMode = LightRenderMode.ForcePixel;

        Selection.activeGameObject = root;
        EditorGUIUtility.PingObject(root);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Studio VR siap. Tempatkan XR Origin pada (0, 0, 0). Ruangan 8 x 8 x 3.5 meter, tertutup, satu lampu redup.");
    }

    private static void BuatKubus(string nama, Transform induk, Vector3 posisi, Vector3 ukuran, Material material)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = nama;
        obj.transform.SetParent(induk, false);
        obj.transform.localPosition = posisi;
        obj.transform.localScale = ukuran;
        obj.GetComponent<MeshRenderer>().sharedMaterial = material;
    }
}

#endif
