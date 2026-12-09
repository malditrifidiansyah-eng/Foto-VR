#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PhotoStudioExteriorBuilder
{
    const string Root = "Assets/PhotoStudioExterior";

    static readonly Dictionary<string, Color> Palette = new Dictionary<string, Color>()
    {
        {"Concrete", new Color(.52f,.49f,.49f)}, {"Charcoal", new Color(.10f,.10f,.13f)},
        {"Burgundy", new Color(.28f,.085f,.13f)}, {"WarmWood", new Color(.39f,.23f,.16f)},
        {"WoodLight", new Color(.54f,.34f,.22f)}, {"WarmWhite", new Color(.88f,.78f,.68f)},
        {"FloorStone", new Color(.58f,.49f,.48f)}, {"StoneAccent", new Color(.36f,.29f,.30f)},
        {"GlassBlue", new Color(.34f,.48f,.55f,.38f)}, {"DoorGlass", new Color(.46f,.56f,.60f,.34f)},
        {"DarkWindow", new Color(.12f,.16f,.20f)}, {"Grass", new Color(.14f,.28f,.10f)},
        {"GrassLight", new Color(.21f,.34f,.11f)}, {"Leaf", new Color(.12f,.32f,.13f)},
        {"Leaf2", new Color(.20f,.42f,.15f)}, {"Leaf3", new Color(.30f,.39f,.13f)},
        {"Flower", new Color(.70f,.29f,.45f)}, {"Flower2", new Color(.82f,.59f,.29f)},
        {"TreeBark", new Color(.29f,.16f,.11f)}, {"GoldGlow", new Color(1f,.66f,.30f)},
        {"LampWhite", new Color(1f,.92f,.70f)}, {"Pot", new Color(.60f,.52f,.48f)},
        {"Backdrop", new Color(.61f,.43f,.64f)}, {"Black", new Color(.045f,.045f,.055f)},
        {"Metal", new Color(.23f,.23f,.25f)}, {"PlantDark", new Color(.07f,.20f,.08f)},
        {"Lens", new Color(.19f,.25f,.30f)}
    };

    [MenuItem("Tools/Photo Studio/Build Exterior Main Menu Scene")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Directory.CreateDirectory(Root + "/Materials");
        Directory.CreateDirectory(Root + "/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var world = new GameObject("PHOTO STUDIO EXTERIOR - Editable 3D Scene");
        var mats = BuildMaterials();
        string[] names = {
            "01_Building","02_Canopy","03_EntryFacade","04_Windows","05_EntranceDoors",
            "06_Walkway","07_Lawn","08_PathLamps","09_RoadSign","10_CameraLogo",
            "11_GardenShrubs","12_Trees","13_EntryPlanters","14_InteriorStudio","15_Rocks"
        };
        foreach (string name in names)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Models/" + name + ".obj");
            if (!prefab) { Debug.LogError("Missing OBJ: " + name); continue; }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = name.Replace('_', ' ');
            go.transform.SetParent(world.transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            foreach (var r in go.GetComponentsInChildren<MeshRenderer>(true))
            {
                var old = r.sharedMaterials;
                for (int i = 0; i < old.Length; i++)
                    if (old[i] && mats.TryGetValue(old[i].name, out var good)) old[i] = good;
                r.sharedMaterials = old;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
        }
        // Walkable physical colliders for Unity VR movement
        BoxCollider(world, "Walkable Road Collider", new Vector3(0,.02f,-10.4f),new Vector3(5.7f,.1f,18.3f));
        BoxCollider(world, "Building Floor Collider", new Vector3(0,.49f,2.0f),new Vector3(18,.15f,7.0f));
        BoxCollider(world, "Left Lawn Collider", new Vector3(-6.55f,.0f,-10.2f),new Vector3(7.1f,.15f,18.2f));
        BoxCollider(world, "Right Lawn Collider", new Vector3(6.55f,.0f,-10.2f),new Vector3(7.1f,.15f,18.2f));
        BoxCollider(world, "Back Wall Collider", new Vector3(0,2.4f,5.35f),new Vector3(18,4.1f,.2f));
        // menu text in WORLD SPACE: replace with interactive VR UI when desired
        MakeText(world.transform, "Photo Studio", new Vector3(-1.45f,3.45f,-.49f),.38f,Color.white);
        MakeText(world.transform, "PHOTO STUDIO", new Vector3(-7.78f,1.45f,-13.93f),.27f,new Color(1f,.83f,.63f));
        MakeText(world.transform, "ENTER  >", new Vector3(-7.18f,.82f,-13.93f),.22f,new Color(1f,.83f,.63f));
        // Outdoor light; independent of studio three lighting setups
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.48f,.39f,.55f);
        var sky = new GameObject("Dusk Sun"); sky.transform.SetParent(world.transform);
        var sun = sky.AddComponent<Light>(); sun.type=LightType.Directional;
        sun.color=new Color(1f,.69f,.50f);sun.intensity=.9f;sun.shadows=LightShadows.Soft;
        sky.transform.rotation=Quaternion.Euler(23, -45, 0);
        foreach (float x in new float[]{-3.7f,3.7f})
            foreach (float z in new float[]{-4.2f,-9.2f,-15f})
                Point(world.transform, "Road Lamp Light",new Vector3(x,1.1f,z),new Color(1,.68f,.38f),2.4f,3.5f);
        foreach (float x in new float[]{-3f,0,3f})
            Point(world.transform,"Canopy Downlight",new Vector3(x,4.33f,-1.55f),new Color(1,.72f,.48f),3f,4f);
        Point(world.transform,"Entrance Warm Lighting",new Vector3(0,3.0f,-.9f),new Color(1,.67f,.37f),2.0f,6f);
        var cameraGO = new GameObject("Preview Camera (replace with XR Origin for VR)");
        var camera = cameraGO.AddComponent<Camera>();camera.tag="MainCamera";
        cameraGO.transform.position=new Vector3(0,2.9f,-22.5f);
        cameraGO.transform.LookAt(new Vector3(0,2.1f,0));
        camera.fieldOfView=63;camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=new Color(.54f,.38f,.68f);
        cameraGO.AddComponent<AudioListener>();
        EditorSceneManager.MarkSceneDirty(scene);
        string path=Root+"/Scenes/PhotoStudio_Exterior_MainMenu.unity";
        EditorSceneManager.SaveScene(scene,path);
        Selection.activeGameObject=world;
        EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<SceneAsset>(path));
        Debug.Log("Photo Studio exterior scene created: "+path);
        EditorUtility.DisplayDialog("Photo Studio", "3D exterior scene created! Open Scenes/PhotoStudio_Exterior_MainMenu.unity. The preview camera is for desktop only; replace it with your XR Origin for VR.", "OK");
    }

    static Dictionary<string,Material> BuildMaterials()
    {
        var result = new Dictionary<string,Material>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader=Shader.Find("Standard");
        foreach(var p in Palette)
        {
            string path=Root+"/Materials/"+p.Key+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat){mat=new Material(shader);mat.name=p.Key;AssetDatabase.CreateAsset(mat,path);}
            mat.color=p.Value;
            if(mat.HasProperty("_BaseColor"))mat.SetColor("_BaseColor",p.Value);
            // Transparent glass if Unity URP; otherwise still usable tinted windows
            if (p.Key=="GlassBlue" || p.Key=="DoorGlass")
            {
                if(mat.HasProperty("_Surface"))
                {mat.SetFloat("_Surface",1); mat.SetFloat("_Blend",0);mat.SetOverrideTag("RenderType","Transparent");mat.renderQueue=3000;
                mat.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite",0);mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");}
                else if(mat.HasProperty("_Mode"))
                {mat.SetFloat("_Mode",3);mat.SetOverrideTag("RenderType","Transparent");mat.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);mat.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);mat.SetInt("_ZWrite",0);mat.DisableKeyword("_ALPHATEST_ON");mat.EnableKeyword("_ALPHABLEND_ON");mat.renderQueue=3000;}
            }
            if (p.Key=="GoldGlow" || p.Key=="LampWhite")
            {mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",p.Value*.65f);}
            EditorUtility.SetDirty(mat);result[p.Key]=mat;
        }
        AssetDatabase.SaveAssets();return result;
    }
    static void Point(Transform root,string name,Vector3 pos,Color color,float intensity,float range)
    {var obj=new GameObject(name);obj.transform.SetParent(root);obj.transform.position=pos;
     var l=obj.AddComponent<Light>();l.type=LightType.Point;l.color=color;l.intensity=intensity;l.range=range;}
    static void BoxCollider(GameObject parent,string name,Vector3 p,Vector3 s)
    {var o=new GameObject(name);o.transform.SetParent(parent.transform);o.transform.position=p;var collider=o.AddComponent<BoxCollider>();collider.size=s;}
    static void MakeText(Transform parent,string value,Vector3 pos,float size,Color color)
    {var o=new GameObject("3D Sign Text - "+value);o.transform.SetParent(parent);o.transform.position=pos;
     o.transform.rotation=Quaternion.Euler(0,180,0);
     var t=o.AddComponent<TextMesh>();t.text=value;t.characterSize=size;t.fontSize=64;t.anchor=TextAnchor.MiddleLeft;t.color=color;
     // TextMesh is a 3D label, not an interactive menu button
    }
}
#endif
