#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public static class FOTOVRStudioBuilder
{
    static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
    static Transform root;
    static readonly string[] colors = { "White", "Black", "Green" };

    [MenuItem("Tools/FOTO-VR/Create Three Studio Demo Scene")]
    public static void CreateThreeStudioDemo()
    {
        if (!EditorUtility.DisplayDialog("FOTO-VR Studio", "Create a new scene with the three photography rooms? Save your current scene first.", "Create", "Cancel")) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        materials.Clear();
        root = new GameObject("FOTO-VR | Three Photo Studios").transform;
        MakeMaterial("White", new Color(.91f,.91f,.91f), 0f);
        MakeMaterial("Black", new Color(.048f,.052f,.064f), 0f);
        MakeMaterial("Green", new Color(.05f,.52f,.16f), 0f);
        MakeMaterial("Wood", new Color(.49f,.34f,.23f), 0f);
        MakeMaterial("Divider", new Color(.32f,.35f,.38f), 0f);
        MakeMaterial("Cyan", new Color(.22f,.68f,.88f), 0f);

        var directional = new GameObject("Global Ambient Directional Light").AddComponent<Light>();
        directional.type = LightType.Directional;
        directional.intensity = .6f;
        directional.transform.rotation = Quaternion.Euler(48, -35, 0);
        directional.transform.SetParent(root);
        RenderSettings.ambientLight = new Color(.50f,.50f,.50f);

        for (int i=0;i<3;i++) MakeRoom(i, colors[i]);
        var vrStart = new GameObject("XR Origin SPAWN HERE (add your existing XR Origin)");
        vrStart.transform.position = new Vector3(-8,0,-2.5f);
        vrStart.transform.SetParent(root);
        var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name="Temporary spawn marker (remove after adding XR Origin)";
        marker.transform.SetParent(vrStart.transform);
        marker.transform.localPosition = new Vector3(0,.015f,0);
        marker.transform.localScale = new Vector3(.28f,.015f,.28f);
        marker.GetComponent<Renderer>().sharedMaterial=materials["Cyan"];

        var scene = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = root.gameObject;
        EditorUtility.DisplayDialog("FOTO-VR Studio", "Three-room demo created. Save the scene with Ctrl+S. The assets are visual models, not pre-programmed photography interactions.","OK");
    }

    static void MakeRoom(int index, string name)
    {
        float cx=(index-1)*8f;
        var group=new GameObject("Studio " + (index+1) + " - " + name).transform;
        group.SetParent(root); group.position=new Vector3(cx,0,0);
        var bg= name=="Black" ? "Black" : name=="Green" ? "Green":"White";
        Cube("Floor", group, new Vector3(0,-.08f,0), new Vector3(7.6f,.16f,7.6f),"Wood");
        Cube("Back Wall", group, new Vector3(0,1.65f,3.8f), new Vector3(7.6f,3.3f,.13f),bg);
        Cube("Left Wall",group,new Vector3(-3.8f,1.65f,0),new Vector3(.13f,3.3f,7.6f),bg);
        Cube("Right Wall",group,new Vector3(3.8f,1.65f,0),new Vector3(.13f,3.3f,7.6f),bg);
        // Front left open, so players can enter or teleport into any room.
        Place("BackDrop_Frame",group,new Vector3(0,0,3.25f),new Vector3(0,180,0));
        if(name=="Green") Place("BackDrop_Green",group,new Vector3(0,.02f,3.24f),Vector3.zero);
        if(name=="Black") Place("BackDrop_Black",group,new Vector3(0,.02f,3.24f),Vector3.zero);
        Place("Photo_Product_Table",group,new Vector3(0,0,1.3f),Vector3.zero);
        Place("Product_Pedestal",group,new Vector3(0,.83f,1.3f),Vector3.zero);
        Place(name=="Black"?"Watch_Product":name=="Green"?"Tumbler":"Perfume_Bottle",group,new Vector3(0,1.55f,1.3f),Vector3.zero);
        Place("Tripod_Camera",group,new Vector3(0,0,-2.25f),Vector3.zero);
        Place("Camera_Mirrorless",group,new Vector3(0,1.64f,-2.25f),Vector3.zero);
        var key=Place("Softbox_Light",group,new Vector3(-1.85f,0,.05f),new Vector3(0,28,0));
        var fill=Place("Softbox_Light",group,new Vector3(1.9f,0,.15f),new Vector3(0,-25,0));
        key.name="Key Light Visual - " + key.name;
        fill.name="Fill Light Visual - " + fill.name;
        Place("Reflector_Disc",group,new Vector3(2.2f,0,2f),new Vector3(0,-40,0));
        Place("Monitor_Preview",group,new Vector3(-2.7f,.82f,-2.2f),new Vector3(0,35,0));
        Place("Camera_Equipment_Shelf",group,new Vector3(2.8f,0,2.4f),new Vector3(0,90,0));
        Place("Studio_Stool",group,new Vector3(2.6f,0,-1.7f),Vector3.zero);
        MakeSpot(group,"Demo Key Light (real Unity spotlight)",new Vector3(-1.8f,2.0f,.15f),new Vector3(0,1.35f,1.3f),name=="Black"?10f:15f);
        MakeSpot(group,"Demo Fill Light (real Unity spotlight)",new Vector3(1.85f,2.0f,.15f),new Vector3(0,1.35f,1.3f),name=="Black"?3f:9f);
    }

    static GameObject Place(string modelName, Transform parent, Vector3 pos, Vector3 rotation)
    {
        var ids=AssetDatabase.FindAssets(modelName + " t:Model");
        GameObject obj=null;
        foreach(var id in ids)
        {
            var path=AssetDatabase.GUIDToAssetPath(id);
            if(System.IO.Path.GetFileNameWithoutExtension(path)==modelName)
            {
                var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if(asset) { obj=(GameObject)PrefabUtility.InstantiatePrefab(asset); break; }
            }
        }
        if(obj==null) {obj=new GameObject("MISSING MODEL: " + modelName);Debug.LogWarning("FOTO-VR could not locate " + modelName + ".obj");}
        obj.name=modelName;
        obj.transform.SetParent(parent);obj.transform.localPosition=pos;obj.transform.localRotation=Quaternion.Euler(rotation);
        return obj;
    }
    static void Cube(string name, Transform parent, Vector3 pos, Vector3 scale, string material)
    {
        var c=GameObject.CreatePrimitive(PrimitiveType.Cube);c.name=name;c.transform.SetParent(parent);
        c.transform.localPosition=pos;c.transform.localScale=scale;c.GetComponent<Renderer>().sharedMaterial=materials[material];
    }
    static void MakeSpot(Transform parent,string name, Vector3 pos, Vector3 target,float intensity)
    {
        var l=new GameObject(name).AddComponent<Light>();l.transform.SetParent(parent);
        l.transform.localPosition=pos;l.transform.LookAt(parent.TransformPoint(target));
        l.type=LightType.Spot;l.range=7;l.spotAngle=65;l.intensity=intensity;
        l.shadows=LightShadows.Soft;
    }
    static void MakeMaterial(string n,Color c,float metallic)
    {
        var shader=Shader.Find("Universal Render Pipeline/Lit");
        if(!shader) shader=Shader.Find("Standard");
        if(!shader) shader=Shader.Find("Sprites/Default");
        var m=new Material(shader);m.name="FOTOVR " + n;
        if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",c);
        if(m.HasProperty("_Color"))m.SetColor("_Color",c);
        if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",metallic);
        materials[n]=m;
    }
}
#endif
