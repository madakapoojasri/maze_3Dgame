using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Adds the "Maze Adventure" menu and sets the project up the first time it is opened:
///  - saves the colour materials into Assets/Resources
///  - creates Assets/Scenes/MazeGame.unity (camera + light + GameManager)
///  - adds the scene to Build Settings
///  - applies phone-friendly Player Settings
/// </summary>
[InitializeOnLoad]
public static class MazeAdventureSetup
{
    const string ScenePath = "Assets/Scenes/MazeGame.unity";
    const string ResourcesFolder = "Assets/Resources";

    static MazeAdventureSetup()
    {
        EditorApplication.delayCall += AutoSetup;
    }

    static void AutoSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        CreateMaterialAssets();
        if (!File.Exists(ScenePath))
        {
            CreateScene(false);
            ApplyMobileSettings();
        }
    }

    [MenuItem("Maze Adventure/Create Game Scene")]
    public static void CreateSceneMenu()
    {
        CreateScene(true);
    }

    [MenuItem("Maze Adventure/Open Game Scene")]
    public static void OpenGameScene()
    {
        if (!File.Exists(ScenePath)) { CreateScene(true); return; }
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(ScenePath);
    }

    [MenuItem("Maze Adventure/Apply Mobile Settings")]
    public static void ApplyMobileSettings()
    {
        PlayerSettings.productName = "Maze Adventure";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.mazeadventure.game");
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.mazeadventure.game");
        Debug.Log("Maze Adventure: mobile settings applied (auto-rotate, package name com.mazeadventure.game).");
    }

    [MenuItem("Maze Adventure/Reset Saved Progress")]
    public static void ResetProgress()
    {
        GameManager.ResetProgress();
        Debug.Log("Maze Adventure: saved levels and best times cleared.");
    }

    static void CreateMaterialAssets()
    {
        if (!Directory.Exists(ResourcesFolder))
        {
            Directory.CreateDirectory(ResourcesFolder);
            AssetDatabase.Refresh();
        }

        bool created = false;
        foreach (GameMaterials.Def def in GameMaterials.All)
        {
            string path = ResourcesFolder + "/" + GameMaterials.ResourceName(def.name) + ".mat";
            if (File.Exists(path)) continue;
            Material m = GameMaterials.CreateMaterial(def.color);
            AssetDatabase.CreateAsset(m, path);
            created = true;
        }
        if (created) AssetDatabase.SaveAssets();
    }

    static void CreateScene(bool askToSave)
    {
        if (askToSave && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        CreateMaterialAssets();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera (the game moves it by itself so the whole maze is visible)
        GameObject camObject = new GameObject("Main Camera");
        camObject.tag = "MainCamera";
        Camera cam = camObject.AddComponent<Camera>();
        camObject.AddComponent<AudioListener>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(30, 39, 51, 255);
        cam.fieldOfView = 50f;
        camObject.transform.position = new Vector3(8f, 22f, -8f);
        camObject.transform.rotation = Quaternion.Euler(68f, 0f, 0f);

        // Light
        GameObject lightObject = new GameObject("Directional Light");
        Light l = lightObject.AddComponent<Light>();
        l.type = LightType.Directional;
        l.intensity = 1f;
        l.shadows = LightShadows.Hard;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.6f, 0.6f, 0.65f);

        // The one object that runs the whole game
        GameObject managerObject = new GameObject("GameManager");
        managerObject.AddComponent<GameManager>();

        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.Refresh();

        Debug.Log("Maze Adventure: scene created at " + ScenePath + ". Press Play!");
    }
}
