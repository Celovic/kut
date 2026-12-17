using UnityEngine;

namespace Kut.Core
{
    public enum Tier { Low = 0, Mid = 1, High = 2 }

    /// <summary>Cihaz kademesini GPU adına göre bulur (04_TEKNIK §3). Elle seçim PlayerPrefs ile.</summary>
    public static class DeviceTier
    {
        const string OverrideKey = "kut.tierOverride";

        public static Tier Detect()
        {
            int ov = PlayerPrefs.GetInt(OverrideKey, -1);
            if (ov >= 0 && ov <= 2) return (Tier)ov;
            if (Application.isEditor) return Tier.High;
            return FromGpu(SystemInfo.graphicsDeviceName, SystemInfo.systemMemorySize);
        }

        public static void SetOverride(Tier? t)
        {
            if (t.HasValue) PlayerPrefs.SetInt(OverrideKey, (int)t.Value);
            else PlayerPrefs.DeleteKey(OverrideKey);
            PlayerPrefs.Save();
        }

        public static Tier FromGpu(string gpu, int ramMb)
        {
            string g = (gpu ?? "").ToLowerInvariant();
            Tier t;
            int adreno = Number(g, "adreno");
            if (adreno > 0)
                t = adreno >= 740 ? Tier.High : adreno >= 700 ? Tier.Mid : Tier.Low;   // 6xx (618/619/642L) = Low
            else if (g.Contains("immortalis") || Has(g, "mali-g710", "mali-g715", "mali-g720", "mali-g925"))
                t = Tier.High;
            else if (Has(g, "mali-g77", "mali-g78", "mali-g610", "mali-g615", "mali-g68"))
                t = Tier.Mid;
            else if (g.Contains("xclipse"))
                t = Tier.Mid;
            else
                t = Tier.Low;                                                      // Mali-G57/G52, PowerVR, bilinmeyen

            if (ramMb > 0 && ramMb < 5500 && t > Tier.Low) t--;                    // 4 GB RAM -> bir kademe düş
            return t;
        }

        static bool Has(string g, params string[] keys)
        {
            foreach (var k in keys) if (g.Contains(k)) return true;
            return false;
        }

        static int Number(string g, string key)
        {
            int i = g.IndexOf(key);
            if (i < 0) return 0;
            int n = 0, digits = 0;
            for (i += key.Length; i < g.Length && digits < 3; i++)
            {
                char c = g[i];
                if (c >= '0' && c <= '9') { n = n * 10 + (c - '0'); digits++; }
                else if (digits > 0) break;
            }
            return n;
        }
    }
}
