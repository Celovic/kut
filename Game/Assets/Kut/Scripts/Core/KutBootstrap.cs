using UnityEngine;

namespace Kut.Core
{
    /// <summary>Oyun açılırken (sahne yüklenmeden) kademeyi bulur, kaliteyi uygular ve sistemleri kurar.</summary>
    public static class KutBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            var tier = DeviceTier.Detect();
            var profile = TierProfile.For(tier);
            profile.Apply();
            Debug.Log($"[KUT] Kademe={tier} GPU={SystemInfo.graphicsDeviceName} API={SystemInfo.graphicsDeviceType} RAM={SystemInfo.systemMemorySize}MB hedef={profile.TargetFps}fps");

            var go = new GameObject("KutSystems");
            Object.DontDestroyOnLoad(go);
            var pm = go.AddComponent<PerfMonitor>();
            pm.Tier = tier;
            pm.Profile = profile;
        }
    }
}
