using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Kut.UI
{
    /// <summary>
    /// Ekrandaki sanal kontroller (03_OYNANIS §2): sol altta joystick, sağ altta Hafif/Ağır/Kaçış/Zıpla.
    /// Input System On-Screen bileşenleri sanal gamepad'e yazar; KutInput'taki gamepad bağlamaları çalışır.
    /// Çalışma anında kodla kurulur (sahne/prefab gerekmez). Dokunmatik yoksa (PC) gizlenir.
    /// </summary>
    public sealed class TouchControls : MonoBehaviour
    {
        [Tooltip("Editörde de göster (fareyle deneme).")]
        public bool ShowInEditor = true;

        public static TouchControls Create(Transform parent = null)
        {
            var go = new GameObject("DokunmatikKontroller");
            if (parent != null) go.transform.SetParent(parent, false);
            return go.AddComponent<TouchControls>();
        }

        void Start()
        {
            bool show = Touchscreen.current != null || (Application.isEditor && ShowInEditor);
            if (!show) { enabled = false; return; }
            EnsureEventSystem();
            Build();
        }

        static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            DontDestroyOnLoad(es);
        }

        void Build()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1f;
            gameObject.AddComponent<GraphicRaycaster>();

            // Sol: joystick (taban + topuz)
            var stickBase = Circle("JoystickTaban", new Vector2(0, 0), new Vector2(330, 330), new Vector2(300, 300), new Color(1, 1, 1, 0.12f));
            var knob = Circle("JoystickTopuz", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(140, 140), new Color(1, 1, 1, 0.35f), stickBase);
            var stick = knob.gameObject.AddComponent<OnScreenStick>();
            stick.controlPath = "<Gamepad>/leftStick";
            stick.movementRange = 110;

            // Sağ: eylem düğmeleri (baş parmak yayı)
            Button("Hafif", "<Gamepad>/buttonWest",  new Vector2(-400, 170), 170, new Color(0.9f, 0.8f, 0.6f, 0.35f));
            Button("Agir",  "<Gamepad>/buttonNorth", new Vector2(-230, 330), 170, new Color(0.9f, 0.3f, 0.2f, 0.35f));
            Button("Kacis", "<Gamepad>/buttonEast",  new Vector2(-180, 120), 140, new Color(0.4f, 0.7f, 1f, 0.35f));
            Button("Zipla", "<Gamepad>/buttonSouth", new Vector2(-560, 90),  120, new Color(1, 1, 1, 0.25f));
            Button("Blok",  "<Gamepad>/leftShoulder", new Vector2(-120, 300), 120, new Color(0.7f, 0.7f, 0.5f, 0.3f));
            Button("Yakala", "<Gamepad>/rightShoulder", new Vector2(-420, 360), 120, new Color(0.9f, 0.6f, 0.2f, 0.3f));
        }

        RectTransform Circle(string name, Vector2 anchor, Vector2 pos, Vector2 size, Color c, RectTransform parent = null)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent != null ? parent : transform, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.color = c;
            img.sprite = CircleSprite();
            return rt;
        }

        void Button(string label, string path, Vector2 fromBottomRight, float size, Color c)
        {
            var rt = Circle(label, new Vector2(1, 0), fromBottomRight, new Vector2(size, size), c);
            var b = rt.gameObject.AddComponent<OnScreenButton>();
            b.controlPath = path;

            var txt = new GameObject("Yazi", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            txt.rectTransform.SetParent(rt, false);
            txt.rectTransform.anchorMin = Vector2.zero; txt.rectTransform.anchorMax = Vector2.one;
            txt.rectTransform.offsetMin = txt.rectTransform.offsetMax = Vector2.zero;
            txt.text = label switch { "Agir" => "AĞIR", "Kacis" => "KAÇ", "Zipla" => "ZIPLA", "Blok" => "BLOK", "Yakala" => "YAKALA", _ => "HAFİF" };
            txt.alignment = TextAnchor.MiddleCenter;
            txt.fontSize = (int)(size * 0.22f);
            txt.color = new Color(1, 1, 1, 0.8f);
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.raycastTarget = false;
        }

        static Sprite s_Circle;
        static Sprite CircleSprite()
        {
            if (s_Circle != null) return s_Circle;
            const int N = 128;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[N * N];
            float r = N / 2f - 1;
            for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(N / 2f, N / 2f));
                byte a = (byte)(Mathf.Clamp01(r - d) * 255);
                px[y * N + x] = new Color32(255, 255, 255, a);
            }
            tex.SetPixels32(px); tex.Apply(false, true);
            s_Circle = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f));
            return s_Circle;
        }
    }
}
