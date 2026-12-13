#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LatteArt.EditorTools
{
    /// <summary>Owner: Tangyt Zhibek (integration). One-click setup, data assets and signed Android builds. Menu: Latte Art.</summary>
    public static class LatteArtSetup
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        const string IconPath = "Assets/Art/AppIcon.png";
        const string AppId = "com.lattelabstudio.latteartstudio";

        [MenuItem("Latte Art/1. Setup Project (scene + Android settings)")]
        public static void Setup()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.companyName = "Latte Lab Studio";
            PlayerSettings.productName = "Latte Art Studio";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AppId);
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            PlayerSettings.bundleVersion = "1.0";
            PlayerSettings.Android.bundleVersionCode = 1;

            AssetDatabase.ImportAsset(IconPath);
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Application);

            CreateDataAssets(false);

            bool needRestart = false;
            try
            {
                var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
                if (assets != null && assets.Length > 0)
                {
                    var so = new SerializedObject(assets[0]);
                    var prop = so.FindProperty("activeInputHandler");
                    if (prop != null && prop.intValue == 1) { prop.intValue = 2; so.ApplyModifiedProperties(); needRestart = true; }
                }
            }
            catch (Exception e) { Debug.LogWarning("Could not set Active Input Handling automatically: " + e.Message); }

            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Latte Art Studio",
                "Setup complete.\n\nScene: " + ScenePath + "\nPackage: " + AppId + "\nData assets: Assets/Resources" +
                (needRestart ? "\n\nInput handling changed to 'Both' - restart the Unity Editor now." :
                 "\n\nIf you see input errors: Project Settings > Player > Active Input Handling = Both (or Input Manager Old)."),
                "OK");
        }

        [MenuItem("Latte Art/3. Create Data Assets (levels + config)")]
        public static void CreateDataAssetsMenu() { CreateDataAssets(true); }

        /// <summary>Creates Assets/Resources/GameConfig.asset and Levels/Level_XX.asset (ScriptableObjects). Existing assets are kept.</summary>
        static void CreateDataAssets(bool report)
        {
            Directory.CreateDirectory("Assets/Resources/Levels");
            const string cfgPath = "Assets/Resources/GameConfig.asset";
            if (AssetDatabase.LoadAssetAtPath<GameConfig>(cfgPath) != null)
            {
                if (report) EditorUtility.DisplayDialog("Latte Art Studio", "Data assets already exist (Assets/Resources). Edit them in the Inspector.", "OK");
                return;
            }
            var defaults = GameConfig.DefaultLevels();
            var list = new LevelData[defaults.Length];
            for (int i = 0; i < defaults.Length; i++)
            {
                string p = "Assets/Resources/Levels/Level_" + (i + 1).ToString("00") + ".asset";
                AssetDatabase.CreateAsset(defaults[i], p);
                list[i] = defaults[i];
            }
            var cfg = ScriptableObject.CreateInstance<GameConfig>();
            cfg.levels = list;
            AssetDatabase.CreateAsset(cfg, cfgPath);
            AssetDatabase.SaveAssets();
            if (report) EditorUtility.DisplayDialog("Latte Art Studio", "Created GameConfig + " + list.Length + " LevelData assets in Assets/Resources.", "OK");
        }

        // ---------- signed release builds ----------
        // Keystore is NEVER stored in the repository. Provide it with environment variables:
        //   LATTE_KEYSTORE_PATH, LATTE_KEYSTORE_PASS, LATTE_KEY_ALIAS, LATTE_KEY_PASS
        [MenuItem("Latte Art/2. Build SIGNED APK + AAB (release)")]
        public static void BuildSigned()
        {
            string ks = Environment.GetEnvironmentVariable("LATTE_KEYSTORE_PATH");
            string ksPass = Environment.GetEnvironmentVariable("LATTE_KEYSTORE_PASS");
            string alias = Environment.GetEnvironmentVariable("LATTE_KEY_ALIAS");
            string keyPass = Environment.GetEnvironmentVariable("LATTE_KEY_PASS");
            if (string.IsNullOrEmpty(ks) || !File.Exists(ks) || string.IsNullOrEmpty(ksPass) || string.IsNullOrEmpty(alias) || string.IsNullOrEmpty(keyPass))
            {
                EditorUtility.DisplayDialog("Signing not configured",
                    "Set environment variables LATTE_KEYSTORE_PATH, LATTE_KEYSTORE_PASS, LATTE_KEY_ALIAS, LATTE_KEY_PASS " +
                    "(see Docs/RELEASE_GUIDE.md), then restart Unity.", "OK");
                return;
            }
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = ks;
            PlayerSettings.Android.keystorePass = ksPass;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = keyPass;
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            Directory.CreateDirectory("Builds");

            EditorUserBuildSettings.buildAppBundle = false;
            Build("Builds/LatteArtStudio.apk");
            EditorUserBuildSettings.buildAppBundle = true;
            Build("Builds/LatteArtStudio.aab");
            EditorUserBuildSettings.buildAppBundle = false;
        }

        [MenuItem("Latte Art/2b. Build debug APK (quick test)")]
        public static void BuildDebug()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            Directory.CreateDirectory("Builds");
            EditorUserBuildSettings.buildAppBundle = false;
            Build("Builds/LatteArtStudio_debug.apk");
        }

        static void Build(string path)
        {
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            Debug.Log("Build " + path + ": " + report.summary.result);
        }
    }
}
#endif
