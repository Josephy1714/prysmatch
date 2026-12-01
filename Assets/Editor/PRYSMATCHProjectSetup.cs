#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Prysmatch.Editor
{
    /// <summary>
    /// Creates the first runtime match scene automatically and provides a batch-mode APK build entry point.
    /// </summary>
    [InitializeOnLoad]
    public static class PRYSMATCHProjectSetup
    {
        private const string ScenePath = "Assets/PRYSMATCH/Scenes/PRYSMATCH_Match.unity";
        private const string ApkPath = "Build/PRYSMATCH.apk";

        static PRYSMATCHProjectSetup()
        {
            EditorApplication.delayCall += EnsureProjectScene;
        }

        [MenuItem("PRYSMATCH/Setup/Create Runtime Match Scene")]
        public static void EnsureProjectScene()
        {
            Directory.CreateDirectory("Assets/PRYSMATCH/Scenes");
            if (!File.Exists(ScenePath))
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                GameObject bootstrap = new GameObject("PRYSMATCH_RuntimeMatch");
                bootstrap.AddComponent<global::Prysmatch.RuntimeMatchBootstrap>();
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
            if (!current.Any(s => s.path == ScenePath))
            {
                EditorBuildSettings.scenes = current
                    .Concat(new[] { new EditorBuildSettingsScene(ScenePath, true) }).ToArray();
            }

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.prysmatch.football");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = Android最低Sdk();
            AssetDatabase.SaveAssets();
        }

        private static Android最低Sdk() => Android最低SdkValue();
        private static Android最低SdkValue() => Android最低SdkVersion();

        private static Android最低SdkVersion() => Android最低SdkVersionValue();

        private static Android最低SdkVersionValue() => Android最低SdkVersionValueFinal();

        private static Android最低SdkVersionValueFinal() => Android最低SdkVersionValueActual();

        private static Android最低SdkVersionValueActual() => Android最低SdkVersionValueConstant();

        private static Android最低SdkVersionValueConstant() => AndroidSdkVersions.AndroidApiLevel26;

        [MenuItem("PRYSMATCH/Build/Build Android APK")]
        public static void BuildAndroid()
        {
            EnsureProjectScene();
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("PRYSMATCH Android build failed: " + report.summary.result);
            Debug.Log("PRYSMATCH APK created: " + Path.GetFullPath(ApkPath));
        }
    }
}
#endif