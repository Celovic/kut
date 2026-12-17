using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Kut.Core
{
    /// <summary>Kademe başına grafik bütçesi (04_TEKNIK §3.2). Çalışma anında URP asset'inin kopyasına uygulanır.</summary>
    public struct TierProfile
    {
        public int TargetFps;
        public float RenderScale, MinRenderScale;
        public float ShadowDistance;
        public int ShadowCascades;
        public int Msaa;
        public int MaxGoreParts, MaxBloodDecals;

        public static TierProfile For(Tier t) => t switch
        {
            Tier.High => new TierProfile { TargetFps = 60, RenderScale = 0.85f, MinRenderScale = 0.65f, ShadowDistance = 45, ShadowCascades = 2, Msaa = 1, MaxGoreParts = 16, MaxBloodDecals = 32 },
            Tier.Mid  => new TierProfile { TargetFps = 30, RenderScale = 0.80f, MinRenderScale = 0.60f, ShadowDistance = 30, ShadowCascades = 1, Msaa = 1, MaxGoreParts = 8,  MaxBloodDecals = 16 },
            _         => new TierProfile { TargetFps = 30, RenderScale = 0.70f, MinRenderScale = 0.55f, ShadowDistance = 20, ShadowCascades = 1, Msaa = 1, MaxGoreParts = 4,  MaxBloodDecals = 8 },
        };

        static UniversalRenderPipelineAsset s_Runtime;

        /// <summary>Etkin URP asset'ini kopyalar (diskteki asset değişmesin) ve profili uygular.</summary>
        public void Apply()
        {
            Application.targetFrameRate = TargetFps;
            QualitySettings.vSyncCount = 0;

            if (s_Runtime == null)
            {
                var src = QualitySettings.renderPipeline as UniversalRenderPipelineAsset
                          ?? GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
                if (src == null) { Debug.LogWarning("[KUT] URP asset bulunamadı"); return; }
                s_Runtime = Object.Instantiate(src);
                s_Runtime.name = src.name + " (Runtime)";
                QualitySettings.renderPipeline = s_Runtime;
            }
            s_Runtime.renderScale = RenderScale;
            s_Runtime.shadowDistance = ShadowDistance;
            s_Runtime.shadowCascadeCount = ShadowCascades;
            s_Runtime.msaaSampleCount = Msaa;
            s_Runtime.upscalingFilter = UpscalingFilterSelection.FSR;
        }

        public static void SetRenderScale(float s)
        {
            if (s_Runtime != null) s_Runtime.renderScale = s;
        }

        public static float CurrentRenderScale => s_Runtime != null ? s_Runtime.renderScale : 1f;
    }
}
