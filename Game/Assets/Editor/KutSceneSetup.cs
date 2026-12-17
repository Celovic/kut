using System.IO;
using Kut.Test;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kut.EditorTools
{
    /// <summary>Faz 0 yük testi sahnesini ve materyallerini üretir; build listesine ilk sahne olarak ekler.</summary>
    public static class KutSceneSetup
    {
        const string MatDir = "Assets/Kut/Materials/Test";
        const string ScenePath = "Assets/Kut/Scenes/StressTest.unity";

        [MenuItem("KUT/Faz 0/Yuk Testi Sahnesini Olustur")]
        public static void CreateStressScene()
        {
            Directory.CreateDirectory(MatDir);
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));

            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var unlit = Shader.Find("Universal Render Pipeline/Unlit");
            var particle = Shader.Find("Universal Render Pipeline/Particles/Unlit");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();

            var arena = new GameObject("StressArena").AddComponent<StressArena>();
            arena.Stone      = Mat("Tas",       lit,      new Color(0.35f, 0.33f, 0.31f), 0.15f);
            arena.Enemy      = Mat("Kormos",    lit,      new Color(0.22f, 0.24f, 0.20f), 0.3f);
            arena.Flesh      = Mat("Et",        lit,      new Color(0.45f, 0.08f, 0.06f), 0.6f);
            arena.Hero       = Mat("Bars",      lit,      new Color(0.55f, 0.42f, 0.30f), 0.35f);
            arena.BloodDecal = Mat("KanIzi",    unlit,    new Color(0.25f, 0.01f, 0.01f), 0f);
            arena.Blood      = Mat("Kan",       particle, new Color(0.55f, 0.02f, 0.02f), 0f);
            arena.Fire       = Mat("Kivilcim",  particle, new Color(1f, 0.6f, 0.2f), 0f, additive: true);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[KUT] Yuk testi sahnesi olusturuldu: " + ScenePath);
        }

        internal static Material Mat(string name, Shader shader, Color color, float smooth, bool additive = false)
        {
            string path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
            m.shader = shader;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            m.enableInstancing = true;
            if (additive)
            {
                m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 2);
                m.SetOverrideTag("RenderType", "Transparent");
                m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); m.SetInt("_DstBlend", (int)BlendMode.One);
                m.SetInt("_ZWrite", 0);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = (int)RenderQueue.Transparent;
            }
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
