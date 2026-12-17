using UnityEngine;

namespace Kut.Combat
{
    /// <summary>Vuruş donması: kısa süre zamanı yavaşlatır. Üst üste gelen istekler uzatmaz, en uzunu geçerli olur.</summary>
    public static class Hitstop
    {
        const float SlowScale = 0.05f;
        static float s_Until;          // gerçek zaman
        static bool s_Active;
        static float s_Restore = 1f;

        public static void Request(float duration)
        {
            if (duration <= 0f) return;
            float until = UnityEngine.Time.unscaledTime + duration;
            if (!s_Active) { s_Restore = UnityEngine.Time.timeScale; s_Active = true; }
            if (until > s_Until) s_Until = until;
            UnityEngine.Time.timeScale = SlowScale;
        }

        /// <summary>Her kare çağrılır (CombatSystems).</summary>
        public static void Tick()
        {
            if (s_Active && UnityEngine.Time.unscaledTime >= s_Until)
            {
                s_Active = false;
                UnityEngine.Time.timeScale = s_Restore;
            }
        }

        public static void Clear()
        {
            if (s_Active) UnityEngine.Time.timeScale = s_Restore;
            s_Active = false;
        }
    }
}
