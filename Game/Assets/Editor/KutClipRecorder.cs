using System.IO;
using Kut.Test;
using UnityEditor;
using UnityEditor.Media;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Kut.EditorTools
{
    /// <summary>
    /// Yük testi sahnesinden 8 sn'lik MP4 klip üretir (Recordings/kut_klip.mp4).
    /// Oyun döngüsü kullanılmaz: sahne elle 1/30 sn adımlarla ilerletilip her kare çizilir (batchmode'da çalışır).
    /// </summary>
    public static class KutClipRecorder
    {
        const int W = 1280, H = 720, Fps = 30, Seconds = 8, Warmup = 30;

        [MenuItem("KUT/Faz 0/8 sn Klip Kaydet")]
        public static void Record()
        {
            EditorSceneManager.OpenScene("Assets/Kut/Scenes/StressTest.unity");
            var prevSim = Physics.simulationMode;
            Physics.simulationMode = SimulationMode.Script;

            var arena = Object.FindFirstObjectByType<StressArena>();
            arena.ManualClock = true;
            arena.ManualStart();
            var cam = Camera.main;

            Directory.CreateDirectory("Recordings");
            string path = Path.GetFullPath("Recordings/kut_klip.mp4");
            if (File.Exists(path)) File.Delete(path);

            var rt = new RenderTexture(W, H, 24) { antiAliasing = 2 };
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var attr = new VideoTrackAttributes
            {
                frameRate = new MediaRational(Fps), width = W, height = H, includeAlpha = false,
                bitRateMode = VideoBitrateMode.High
            };
            const float dt = 1f / Fps;
            using (var enc = new MediaEncoder(path, attr))
            {
                for (int f = -Warmup; f < Seconds * Fps; f++)
                {
                    arena.Step(dt);
                    if (f < 0) continue;
                    cam.targetTexture = rt;
                    cam.Render();
                    cam.targetTexture = null;
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
                    tex.Apply();
                    RenderTexture.active = null;
                    enc.AddFrame(tex);
                    if (f % 60 == 0) Debug.Log("[KUT] kare " + f);
                    if (f == 120) File.WriteAllBytes("Recordings/kare120.jpg", tex.EncodeToJPG(85));
                }
            }
            Physics.simulationMode = prevSim;
            Debug.Log("[KUT] Klip kaydedildi: " + path);
        }
    }
}
