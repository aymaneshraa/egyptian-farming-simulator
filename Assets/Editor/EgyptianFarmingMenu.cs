using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class EgyptianFarmingMenu
{
    [MenuItem("Egyptian Farming/Create Prototype Scene")]
    public static void CreatePrototypeScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        RenderSettings.ambientLight = new Color(.62f,.62f,.62f);
        var lightObject = new GameObject("Sun Light");
        var sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        var worldObject = new GameObject("Farming World");
        var world = worldObject.AddComponent<FarmingWorld>();
        var dayNight = worldObject.AddComponent<FarmDayNightCycle>();
        dayNight.timeOfDay = 8f;

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Village Ground";
        ground.transform.localScale = new Vector3(8,1,8);
        ground.GetComponent<Renderer>().material.color = new Color(.72f,.58f,.36f);

        var canal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        canal.name = "Irrigation Canal";
        canal.transform.position = new Vector3(-8,-.1f,0);
        canal.transform.localScale = new Vector3(2,.2f,28);
        canal.GetComponent<Renderer>().material.color = new Color(.12f,.42f,.72f);

        for (int i=0; i<9; i++)
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.name = "Farm Plot " + (i+1);
            p.transform.position = new Vector3(-2+(i%3)*4,.08f,-2+(i/3)*4);
            p.transform.localScale = new Vector3(3.6f,.15f,3.6f);
            p.AddComponent<FarmingPlot>();
        }

        for (int i=0; i<6; i++)
        {
            var h = GameObject.CreatePrimitive(PrimitiveType.Cube);
            h.name = "Rural House " + (i+1);
            h.transform.position = new Vector3(9+(i%3)*3,1,6+(i/3)*5);
            h.transform.localScale = new Vector3(2.5f,2,2.5f);
            h.GetComponent<Renderer>().material.color = new Color(.78f,.68f,.5f);
        }

        for (int i=0; i<8; i++)
        {
            var palm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            palm.name = "Palm Tree " + (i+1);
            palm.transform.position = new Vector3(-3+(i%4)*4,2,10+(i/4)*5);
            palm.transform.localScale = new Vector3(.35f,2,.35f);
            palm.GetComponent<Renderer>().material.color = new Color(.35f,.22f,.1f);
        }

        var farmer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        farmer.name = "Farmer";
        farmer.transform.position = new Vector3(0,1,-7);
        Object.DestroyImmediate(farmer.GetComponent<CapsuleCollider>());
        var cc = farmer.AddComponent<CharacterController>();
        cc.height = 2;
        cc.radius = .4f;
        var control = farmer.AddComponent<FarmerController>();

        var fpObject = new GameObject("First Person Camera");
        var fpCamera = fpObject.AddComponent<Camera>();
        fpCamera.tag = "MainCamera";
        fpObject.transform.SetParent(farmer.transform);
        fpObject.transform.localPosition = new Vector3(0,.65f,0);

        var tpObject = new GameObject("Third Person Camera");
        tpObject.AddComponent<Camera>();
        tpObject.tag = "Untagged";
        control.firstPersonCamera = fpObject.transform;
        control.thirdPersonCamera = tpObject.transform;
        world.Farmer = farmer.transform;

        var tractor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tractor.name = "Prototype Tractor";
        tractor.transform.position = new Vector3(5,.8f,-5);
        tractor.transform.localScale = new Vector3(2.2f,1.5f,3.4f);
        tractor.GetComponent<Renderer>().material.color = new Color(.8f,.15f,.08f);
        world.Tractor = tractor.AddComponent<TractorVehicle>();

        new GameObject("Arabic HUD").AddComponent<FarmingHUD>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/FarmingPrototype.unity");
        Selection.activeGameObject = worldObject;
    }
}