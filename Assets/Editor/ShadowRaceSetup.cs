using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
#if SHADOW_FUSION
using Fusion;
#endif

/// <summary>One-time installer after importing the licensed Photon Fusion 2 SDK.</summary>
public static class ShadowRaceSetup
{
    private const string Define = "SHADOW_FUSION";
    private const string ResourceRoot = "Assets/Resources/ShadowRace";
    private const string PrefabPath = ResourceRoot + "/RacePeer.prefab";

    [MenuItem("Shadow Switch/Multiplayer/1 - Enable Fusion scripts")]
    public static void Enable()
    {
        if (!AppDomain.CurrentDomain.GetAssemblies().Any(assembly => assembly.GetType("Fusion.NetworkRunner") != null))
        {
            EditorUtility.DisplayDialog("Photon Fusion missing", "Import Photon Fusion 2 first, then run this menu again.", "OK");
            return;
        }

        AddDefine(NamedBuildTarget.Standalone);
        AddDefine(NamedBuildTarget.WebGL);
        AddDefine(NamedBuildTarget.Android);
        Debug.Log("Shadow Race: Fusion symbols enabled. Wait for script compilation, then choose 2 - Generate network prefab.");
    }

    private static void AddDefine(NamedBuildTarget target)
    {
        string[] existing = PlayerSettings.GetScriptingDefineSymbols(target)
            .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        if (existing.Contains(Define)) return;
        PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", existing.Append(Define)));
    }

    [MenuItem("Shadow Switch/Multiplayer/2 - Generate network prefab")]
    public static void Generate()
    {
#if SHADOW_FUSION
        if (!AssetDatabase.IsValidFolder(ResourceRoot))
            AssetDatabase.CreateFolder("Assets/Resources", "ShadowRace");
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (existing != null && existing.GetComponent<NetworkObject>() != null &&
            existing.GetComponent<ShadowRacePeer>() != null)
        {
            Selection.activeObject = existing;
            Debug.Log("Shadow Race: network prefab already exists. Check Fusion's object table.");
            return;
        }

        GameObject root = new GameObject("RacePeer");
        try
        {
            root.AddComponent<NetworkObject>();
            root.AddComponent<ShadowRacePeer>();
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            if (asset == null) throw new InvalidOperationException("Could not save the network prefab.");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = asset;
            Debug.Log("Shadow Race: prefab created. Open Fusion > Network Project Config, rebuild the object table, then test two clients.");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
#else
        EditorUtility.DisplayDialog("Enable Fusion", "Run 1 - Enable Fusion scripts, wait for Unity to compile, then try again.", "OK");
#endif
    }

    [MenuItem("Shadow Switch/Multiplayer/3 - Validate source setup")]
    public static void ValidateSetup()
    {
        bool sceneExists = EditorBuildSettings.scenes.Any(scene =>
            scene.enabled && scene.path == "Assets/Scenes/ShadowRace.unity");
        if (!sceneExists) Debug.LogError("Shadow Race scene is missing from the build scene list.");
        else Debug.Log("Shadow Race scene is enabled in the build scene list.");
#if SHADOW_FUSION
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null || prefab.GetComponent<NetworkObject>() == null ||
            prefab.GetComponent<ShadowRacePeer>() == null)
            Debug.LogError("Generate the RacePeer prefab before building.");
        else Debug.Log("RacePeer prefab contains both required Fusion components. This is not a network connectivity test.");
#else
        Debug.LogWarning("Fusion is not enabled for this build target. Multiplayer cannot connect.");
#endif
    }
}
