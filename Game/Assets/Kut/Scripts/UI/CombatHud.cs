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

        Image _fill, _trail;
        Text _kut;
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
        }
    }
}
