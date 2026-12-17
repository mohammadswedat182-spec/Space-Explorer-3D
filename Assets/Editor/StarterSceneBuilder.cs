#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class StarterSceneBuilder
{
    [MenuItem("Tools/Space Explorer/Create Starter Scene")]
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "StarterWorld";

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "EarthBase_Ground";
        ground.transform.localScale = new Vector3(8f, 1f, 8f);
        SetColor(ground, new Color(0.18f, 0.32f, 0.22f));

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Astronaut_Player";
        player.transform.position = new Vector3(0f, 1.1f, 0f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.45f;
        player.AddComponent<PlayerInventory>();
        player.AddComponent<PlayerController>();

        Camera cam = Camera.main;
        if (cam != null)
        {
            CameraFollow follow = cam.gameObject.AddComponent<CameraFollow>();
            follow.target = player.transform;
            player.GetComponent<PlayerController>().cameraTransform = cam.transform;
        }

        GameObject rocket = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rocket.name = "Starter_Rocket";
        rocket.transform.position = new Vector3(4f, 1.8f, 3f);
        rocket.transform.localScale = new Vector3(0.7f, 1.8f, 0.7f);
        SetColor(rocket, new Color(0.78f, 0.82f, 0.9f));
        RocketFuelSystem fuel = rocket.AddComponent<RocketFuelSystem>();

        GameObject station = new GameObject("Rocket_Refuel_Station");
        station.transform.position = rocket.transform.position + Vector3.left * 1.5f;
        SphereCollider trigger = station.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 2.5f;
        RocketFuelStation refuel = station.AddComponent<RocketFuelStation>();
        refuel.rocket = fuel;

        for (int i = 0; i < 12; i++)
        {
            GameObject crystal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crystal.name = "Blue_Crystal_" + (i + 1);
            crystal.transform.position = new Vector3(Random.Range(-12f, 12f), 0.65f, Random.Range(-12f, 12f));
            crystal.transform.localScale = Vector3.one * 0.55f;
            SetColor(crystal, new Color(0.05f, 0.65f, 1f));
            SphereCollider crystalCollider = crystal.GetComponent<SphereCollider>();
            crystalCollider.isTrigger = true;
            crystal.AddComponent<ResourceNode>();
        }

        GameObject baseMarker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseMarker.name = "Base_Platform";
        baseMarker.transform.position = new Vector3(0f, 0.1f, 0f);
        baseMarker.transform.localScale = new Vector3(4f, 0.1f, 4f);
        SetColor(baseMarker, new Color(0.25f, 0.3f, 0.38f));

        if (cam != null)
        {
            cam.transform.position = player.transform.position + new Vector3(0f, 5f, -7f);
            cam.transform.LookAt(player.transform.position + Vector3.up);
        }

        string folder = "Assets/Scenes";
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        EditorSceneManager.SaveScene(scene, folder + "/StarterWorld.unity");
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Space Explorer", "StarterWorld scene created in Assets/Scenes.", "OK");
    }

    static void SetColor(GameObject obj, Color color)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer == null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        renderer.sharedMaterial = material;
    }
}
#endif
