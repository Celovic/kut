using UnityEngine;

namespace Kut.Core
{
    /// <summary>Android ısı durumu ve pil sıcaklığı (JNI). Editörde -1 döner. Saniyede en fazla birkaç kez çağrılmalı.</summary>
    public static class AndroidThermal
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject s_Power, s_Activity;
        static AndroidJavaObject Activity => s_Activity ??= new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
#endif

        /// <summary>0 yok,1 hafif,2 orta,3 ağır,4 kritik,5 acil,6 kapanma; -1 bilinmiyor.</summary>
        public static int ThermalStatus()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                s_Power ??= Activity.Call<AndroidJavaObject>("getSystemService", "power");
                return s_Power.Call<int>("getCurrentThermalStatus");
            }
            catch { return -1; }
#else
            return -1;
#endif
        }

        /// <summary>
        /// ADPF ısı payı tahmini (Android 11+): 0 serin, 1.0 = kısma eşiği. forecastSec saniye sonrası için.
        /// Desteklenmiyorsa ya da cihaz NaN döndürürse -1. Google: en fazla saniyede bir çağır.
        /// </summary>
        public static float Headroom(int forecastSec = 10)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                if (s_Sdk < 0) s_Sdk = new AndroidJavaClass("android.os.Build$VERSION").GetStatic<int>("SDK_INT");
                if (s_Sdk < 30) return -1f;
                s_Power ??= Activity.Call<AndroidJavaObject>("getSystemService", "power");
                float h = s_Power.Call<float>("getThermalHeadroom", forecastSec);
                return float.IsNaN(h) ? -1f : h;
            }
            catch { return -1f; }
#else
            return -1f;
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        static int s_Sdk = -1;
#endif

        /// <summary>Pil sıcaklığı °C; -1 bilinmiyor.</summary>
        public static float BatteryTempC()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var filter = new AndroidJavaObject("android.content.IntentFilter", "android.intent.action.BATTERY_CHANGED");
                using var intent = Activity.Call<AndroidJavaObject>("registerReceiver", null, filter);
                return intent == null ? -1f : intent.Call<int>("getIntExtra", "temperature", -10) / 10f;
            }
            catch { return -1f; }
#else
            return -1f;
#endif
        }

        public static string StatusName(int s) => s switch
        {
            0 => "normal", 1 => "hafif", 2 => "orta", 3 => "AGIR", 4 => "KRITIK", 5 => "ACIL", 6 => "KAPANMA", _ => "?"
        };
    }
}
