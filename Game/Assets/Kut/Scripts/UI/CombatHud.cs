using Kut.Combat;
using Kut.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace Kut.UI
{
    /// <summary>Dövüş göstergesi: sol üstte can çubuğu (gecikmeli hasar izi ile) ve Kut sayısı. Kodla kurulur.</summary>
    public sealed class CombatHud : MonoBehaviour
    {
        public Health Player;
        public Kut.Player.PlayerController Controller;

        Image _fill, _trail;
        Text _kut, _prompt;
        Image _promptBar;
        float _trailValue = 1f;
        int _shownKut = -1;

        void Start()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 90;
            var s = gameObject.AddComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1f;

            var frame = Rect("CanCercevesi", transform, new Vector2(60, -60), new Vector2(620, 34), new Color(0, 0, 0, 0.55f));
            _trail = Bar("CanIzi", frame, new Color(0.95f, 0.85f, 0.6f, 0.9f));
            _fill  = Bar("Can",    frame, new Color(0.75f, 0.08f, 0.06f, 1f));

            _kut = new GameObject("Kut", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            var rt = _kut.rectTransform; rt.SetParent(transform, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(60, -110); rt.sizeDelta = new Vector2(500, 60);
            _kut.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _kut.fontSize = 40; _kut.color = new Color(1f, 0.82f, 0.35f);
            _kut.raycastTarget = false;
            // Orta: bitirici tuş istemi + süre çubuğu, ya da yakalama ipucu
            _prompt = new GameObject("Istem", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            var prt = _prompt.rectTransform; prt.SetParent(transform, false);
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.62f);
            prt.sizeDelta = new Vector2(900, 160);
            _prompt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _prompt.fontSize = 96; _prompt.fontStyle = FontStyle.Bold; _prompt.alignment = TextAnchor.MiddleCenter;
            _prompt.color = Color.white; _prompt.raycastTarget = false;
            var shadow = _prompt.gameObject.AddComponent<Outline>(); shadow.effectColor = new Color(0, 0, 0, 0.8f); shadow.effectDistance = new Vector2(3, -3);
            var barFrame = Rect("IstemCubugu", transform, Vector2.zero, new Vector2(500, 18), new Color(0, 0, 0, 0.5f));
            barFrame.anchorMin = barFrame.anchorMax = barFrame.pivot = new Vector2(0.5f, 0.54f);
            barFrame.anchoredPosition = Vector2.zero;
            _promptBar = Bar("IstemSure", barFrame, new Color(1f, 0.8f, 0.3f));
            _promptBar.transform.parent.gameObject.SetActive(false);
            _prompt.text = "";
        }

        static RectTransform Rect(string n, Transform parent, Vector2 pos, Vector2 size, Color c)
        {
            var img = new GameObject(n, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            var rt = img.rectTransform; rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            img.color = c; img.raycastTarget = false;
            return rt;
        }

        static Image Bar(string n, RectTransform frame, Color c)
        {
            var img = new GameObject(n, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            var rt = img.rectTransform; rt.SetParent(frame, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(4, 4); rt.offsetMax = new Vector2(-4, -4);
            rt.pivot = new Vector2(0, 0.5f);
            img.color = c; img.raycastTarget = false;
            return img;
        }

        void Update()
        {
            if (Player != null && _fill != null)
            {
                float v = Player.Current / Player.Max;
                _fill.rectTransform.localScale = new Vector3(v, 1, 1);
                _trailValue = v > _trailValue ? v : Mathf.MoveTowards(_trailValue, v, Time.unscaledDeltaTime * 0.6f);
                _trail.rectTransform.localScale = new Vector3(_trailValue, 1, 1);
            }
            if (_kut != null && KutWallet.Kut != _shownKut)
            {
                _shownKut = KutWallet.Kut;
                _kut.text = "KUT  " + _shownKut;          // değişince bir kez ayırır
            }
            UpdatePrompt();
        }

        string _shownPrompt;

        void UpdatePrompt()
        {
            if (_prompt == null || Controller == null) return;
            string text = "";
            bool bar = false;
            var f = Controller.Finisher;
            if (Controller.Current == Kut.Player.PlayerController.State.Finishing && f.IsRunning)
            {
                if (!f.InGap)
                {
                    text = f.Expected switch
                    {
                        QteButton.Light => "HAFİF!", QteButton.Heavy => "AĞIR!", QteButton.Dodge => "KAÇ!", _ => "ZIPLA!"
                    };
                    bar = true;
                    _promptBar.rectTransform.localScale = new Vector3(Mathf.Clamp01(f.TimeLeft01), 1, 1);
                }
            }
            else if (Controller.GrabCandidate != null) text = "YAKALA";
            if (!ReferenceEquals(text, _shownPrompt)) { _prompt.text = text; _shownPrompt = text; }
            _promptBar.transform.parent.gameObject.SetActive(bar);
        }
    }
}
