using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Kut.EditorTools
{
    /// <summary>Komut satırından Android test APK'sı üretir (Tools/BUILD.bat çağırır).</summary>
    public static class KutBuild
    {
        const string OutDir = "Builds/Android";
        const string ApkName = "Kut.apk";

        [MenuItem("KUT/Build/Android Test APK")]
        public static void BuildAndroid()
        {
            PlayerSettings.companyName = "Celovic";
            PlayerSettings.productName = "KUT";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.celovic.kut");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { UnityEngine.Rendering.GraphicsDeviceType.Vulkan, UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
            EditorUserBuildSettings.buildAppBundle = false;

            // Yatay ekran (iki yön), dikey kapalı
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            // CPU/GPU kare süresi ölçümü (çözünürlük ayarı boş kapasiteyi görebilsin)
            PlayerSettings.enableFrameTimingStats = true;

            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0)
                scenes = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).ToArray();

            Directory.CreateDirectory(OutDir);
            var opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(OutDir, ApkName),
                target = BuildTarget.Android,
                options = Environment.GetCommandLineArgs().Contains("-development")
                    ? BuildOptions.Development | BuildOptions.ConnectWithProfiler : BuildOptions.None
            };

            BuildReport r = BuildPipeline.BuildPlayer(opts);
            var s = r.summary;
            Debug.Log($"KUT_BUILD_RESULT {s.result} size={s.totalSize / (1024 * 1024)}MB time={s.totalTime} errors={s.totalErrors}");
            if (Application.isBatchMode) EditorApplication.Exit(s.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
