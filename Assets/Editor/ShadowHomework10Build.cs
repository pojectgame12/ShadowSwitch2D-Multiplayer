using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
#if SHADOW_FUSION
using Fusion;
using Fusion.Photon.Realtime;
#endif

/// <summary>Exports all enabled scenes; does not replace local Photon settings or Git history.</summary>
public static class ShadowHomework10Build
{
    [MenuItem("Shadow Switch/Homework 10/Build Android APK")]
    public static void BuildAndroid()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Debug.LogError("Install Android Build Support, SDK/NDK Tools and OpenJDK via Unity Hub first.");
            return;
        }
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            if (EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                Debug.Log("Switched to Android. Wait for import/compilation; run Build Android APK again.");
            return;
        }
#if SHADOW_FUSION
        if (!PhotonAppSettings.TryGetGlobal(out var photonSettings) ||
            string.IsNullOrWhiteSpace(photonSettings.AppSettings.AppIdFusion))
        {
            Debug.LogError("Set your existing Photon Fusion App ID in Fusion Hub before building.");
            return;
        }
        GameObject peer = Resources.Load<GameObject>(ShadowRaceLocal.PeerResource);
        if (peer == null || peer.GetComponent<NetworkObject>() == null || peer.GetComponent<ShadowRacePeer>() == null)
        {
            Debug.LogError("RacePeer prefab is missing or invalid. Run Multiplayer setup.");
            return;
        }
#else
        Debug.LogError("Enable SHADOW_FUSION for Android first using Multiplayer > 1 - Enable Fusion scripts.");
        return;
#endif
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0 || scenes[0] != "Assets/Scenes/MainMenu.unity" ||
            !scenes.Contains("Assets/Scenes/ShadowRace.unity") ||
            scenes.Any(s => AssetDatabase.LoadAssetAtPath<SceneAsset>(s) == null))
        {
            Debug.LogError("Build scenes are missing. Ensure MainMenu is first and ShadowRace is enabled.");
            return;
        }

        EditorUserBuildSettings.buildAppBundle = false;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        string id = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
        if (string.IsNullOrEmpty(id) || id.StartsWith("com.DefaultCompany.", StringComparison.OrdinalIgnoreCase) ||
            id.StartsWith("com.unity.", StringComparison.OrdinalIgnoreCase))
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.shadowswitch.game");

        string path = Path.GetFullPath("Builds/Android/ShadowSwitch2D.apk");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = path,
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log("APK build succeeded: " + path);
        else
            Debug.LogError("APK build did not succeed: " + report.summary.result);
    }
}
