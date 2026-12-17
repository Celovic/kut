using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kut.Core
{
    /// <summary>
    /// Kare süresi ölçer, ısıya göre çözünürlüğü ayarlar (04_TEKNIK §4), ekrana gösterge çizer ve
    /// persistentDataPath/perf/*.csv dosyasına 5 sn'de bir kayıt yazar. 3 parmakla dokun: göstergeyi aç/kapat.
    /// </summary>
    public sealed class PerfMonitor : MonoBehaviour
    {
        public Tier Tier;
        public TierProfile Profile;

        const int Window = 120;                     // son 120 kare
        readonly float[] _ms = new float[Window];
        int _idx, _count;

        float _sampleTimer, _scaleTimer, _logTimer, _goodTime;
        int _thermal = -1;
        float _headroom = -1f;                     // ADPF 10 sn tahmini
        float _battery = -1f;
        float _avgMs, _worstMs, _fps;
        float _cpuMs = -1f, _gpuMs = -1f;          // FrameTimingManager: gerçek iş süresi (kilitli FPS'te boş kapasiteyi gösterir)
        readonly FrameTiming[] _ft = new FrameTiming[1];
        const float GraceSec = 6f;                 // açılış yüklemesini yavaşlama sanma
        int _stutters;                              // hedefin 2 katını aşan kareler (toplam)
        bool _show;
        bool _prevThreeTouch;

        StreamWriter _csv;
        readonly StringBuilder _sb = new StringBuilder(256);
        string _hud = "";
        GUIStyle _style;

        void Start()
        {
            _show = Debug.isDebugBuild;
            try
            {
                string dir = Path.Combine(Application.persistentDataPath, "perf");
                Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");
                _csv = new StreamWriter(file, false, Encoding.UTF8) { AutoFlush = true };
                _csv.WriteLine($"# KUT perf | {SystemInfo.deviceModel} | {SystemInfo.graphicsDeviceName} | {SystemInfo.graphicsDeviceType} | RAM {SystemInfo.systemMemorySize}MB | tier {Tier}");
                _csv.WriteLine("t_sec,fps,avg_ms,worst_ms,cpu_ms,gpu_ms,stutters,render_scale,thermal,headroom,battery_c,mem_mb");
            }
            catch (System.Exception e) { Debug.LogWarning("[KUT] perf log açılamadı: " + e.Message); }
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime * 1000f;
            _ms[_idx] = dt; _idx = (_idx + 1) % Window; if (_count < Window) _count++;
            float targetMs = 1000f / Profile.TargetFps;
            if (dt > targetMs * 2f && Time.frameCount > 60) _stutters++;

            HandleToggle();
            SampleFrameTiming();

            _sampleTimer += Time.unscaledDeltaTime;
            if (_sampleTimer >= 0.5f)
            {
                _sampleTimer = 0f;
                ComputeStats();
                if (_show) BuildHud();
            }

            _scaleTimer += Time.unscaledDeltaTime;
            if (_scaleTimer >= 2f) { _scaleTimer = 0f; _thermal = AndroidThermal.ThermalStatus(); _headroom = AndroidThermal.Headroom(10); AdjustScale(targetMs); }

            _logTimer += Time.unscaledDeltaTime;
            if (_logTimer >= 5f) { _logTimer = 0f; _battery = AndroidThermal.BatteryTempC(); WriteLog(); }
        }

        void SampleFrameTiming()
        {
            FrameTimingManager.CaptureFrameTimings();
            if (FrameTimingManager.GetLatestTimings(1, _ft) == 0) return;
            float cpu = (float)_ft[0].cpuMainThreadFrameTime, gpu = (float)_ft[0].gpuFrameTime;
            // Yumuşatılmış (üstel ortalama)
            if (cpu > 0f) _cpuMs = _cpuMs < 0f ? cpu : Mathf.Lerp(_cpuMs, cpu, 0.05f);
            if (gpu > 0f) _gpuMs = _gpuMs < 0f ? gpu : Mathf.Lerp(_gpuMs, gpu, 0.05f);
        }

        /// <summary>Kare başına gerçek iş (CPU ana iş parçacığı ile GPU'nun büyüğü); ölçülemiyorsa -1.</summary>
        float WorkMs => Mathf.Max(_cpuMs, _gpuMs);

        void ComputeStats()
        {
            float sum = 0f, worst = 0f;
            for (int i = 0; i < _count; i++) { sum += _ms[i]; if (_ms[i] > worst) worst = _ms[i]; }
            _avgMs = _count > 0 ? sum / _count : 0f;
            _worstMs = worst;
            _fps = _avgMs > 0f ? 1000f / _avgMs : 0f;
        }

        /// <summary>Isınma veya yavaşlamada çözünürlüğü düşür; 10 sn rahatsa yavaşça geri yükselt.</summary>
        void AdjustScale(float targetMs)
        {
            if (Time.realtimeSinceStartup < GraceSec) return;
            float s = TierProfile.CurrentRenderScale;
            // Isınma: durum "orta" ve üstü ya da 10 sn sonra kısma eşiğinin %85ine yaklaşılacağı tahmini (erken önlem)
            bool hot = _thermal >= 2 || _headroom >= 0.85f;
            bool cool = _thermal <= 1 && _headroom < 0.70f;  // -1 (bilinmiyor) de serin sayılır
            bool slow = _avgMs > targetMs * 1.10f;

            if (hot || slow)
            {
                _goodTime = 0f;
                float ns = Mathf.Max(Profile.MinRenderScale, s - (_thermal >= 3 || _headroom >= 1f ? 0.10f : 0.05f));
                if (ns < s) TierProfile.SetRenderScale(ns);
            }
            // Boş kapasite: FPS kilitliyken kare süresi hep hedefe eşittir; gerçek işe bak.
            // Ölçüm yoksa (-1) eski kurala düş: kare süresi hedefin altında.
            else if (cool && (WorkMs > 0f ? WorkMs < targetMs * 0.70f : _avgMs < targetMs * 0.85f))
            {
                _goodTime += 2f;
                if (_goodTime >= 10f && s < Profile.RenderScale)
                {
                    _goodTime = 0f;
                    TierProfile.SetRenderScale(Mathf.Min(Profile.RenderScale, s + 0.05f));
                }
            }
        }

        void HandleToggle()
        {
            var ts = Touchscreen.current;
            int n = 0;
            if (ts != null) foreach (var t in ts.touches) if (t.press.isPressed) n++;
            bool three = n >= 3;
            if (three && !_prevThreeTouch) { _show = !_show; if (_show) BuildHud(); }
            _prevThreeTouch = three;
            if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame) { _show = !_show; if (_show) BuildHud(); }
        }

        void BuildHud()
        {
            _sb.Clear();
            _sb.Append("KUT ").Append(Tier).Append(" | ").Append(_fps.ToString("0.0")).Append(" fps / hedef ").Append(Profile.TargetFps).Append('\n');
            _sb.Append("ort ").Append(_avgMs.ToString("0.0")).Append(" ms  en kötü ").Append(_worstMs.ToString("0.0")).Append(" ms  takılma ").Append(_stutters).Append('\n');
            _sb.Append("çözünürlük x").Append(TierProfile.CurrentRenderScale.ToString("0.00"))
               .Append("  ısı ").Append(AndroidThermal.StatusName(_thermal))
               .Append(" pay ").Append(_headroom < 0 ? "?" : _headroom.ToString("0.00"))
               .Append("  pil ").Append(_battery < 0 ? "?" : _battery.ToString("0.0") + "°C").Append('\n');
            _sb.Append("iş CPU ").Append(_cpuMs < 0 ? "?" : _cpuMs.ToString("0.0")).Append(" / GPU ").Append(_gpuMs < 0 ? "?" : _gpuMs.ToString("0.0")).Append(" ms\n");
            _sb.Append(SystemInfo.graphicsDeviceName).Append(" | ").Append(SystemInfo.graphicsDeviceType);
            _hud = _sb.ToString();
        }

        void WriteLog()
        {
            if (_csv == null) return;
            long mem = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            _csv.WriteLine(string.Format(ci, "{0:0},{1:0.0},{2:0.0},{3:0.0},{4:0.0},{5:0.0},{6},{7:0.00},{8},{9:0.00},{10:0.0},{11}",
                Time.realtimeSinceStartup, _fps, _avgMs, _worstMs, _cpuMs, _gpuMs, _stutters, TierProfile.CurrentRenderScale, _thermal, _headroom, _battery, mem));
        }

        void OnGUI()
        {
            if (!_show) return;
            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 45) };
                _style.normal.textColor = Color.white;
                _style.normal.background = Texture2D.blackTexture;
            }
            GUI.color = new Color(1, 1, 1, 0.85f);
            // Sağ üst köşe: can çubuğu ve Kut sayısıyla çakışmasın
            float w = Screen.width * 0.42f, h = _style.fontSize * 7f;
            GUI.Label(new Rect(Screen.width - w - 10, 10, w, h), _hud, _style);
        }

        void OnDestroy() { _csv?.Dispose(); _csv = null; }
    }
}
