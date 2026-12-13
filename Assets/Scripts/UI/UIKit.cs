using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LatteArt
{
    /// <summary>Owner: Nurzhanuly Arman. Code-built uGUI helpers + procedural sprites (no art files needed).</summary>
    public static class UIKit
    {
        public static Font UiFont;
        public static Sprite Circle, Rounded, Star, Pitcher;
        public const float PitcherTexSize = 320f;
        public static readonly Vector2 PitcherTip = new Vector2(90f, 60f);

        public static readonly Color Cream = new Color(0.98f, 0.93f, 0.85f);
        public static readonly Color Espresso = new Color(0.24f, 0.14f, 0.09f);
        public static readonly Color Caramel = new Color(0.78f, 0.49f, 0.25f);
        public static readonly Color Mint = new Color(0.36f, 0.62f, 0.45f);
        public static readonly Color Rose = new Color(0.80f, 0.35f, 0.33f);
        public static readonly Color Stone = new Color(0.72f, 0.66f, 0.60f);
        public static readonly Color Gold = new Color(1f, 0.78f, 0.2f);
        public static readonly Color MilkWhite = new Color(0.99f, 0.97f, 0.92f);

        static bool inited;

        public static void Init()
        {
            if (inited) return;
            inited = true;
            UiFont = LoadFont();
            Circle = MakeCircle();
            Rounded = MakeRounded();
            Star = MakeStar();
            Pitcher = MakePitcher();
        }

        // OS font first (Roboto on Android) so Cyrillic and Kazakh letters (ә ғ қ ң ө ұ ү һ і) always render.
        static Font LoadFont()
        {
            Font f = null;
            try { f = Font.CreateDynamicFontFromOSFont(new[] { "Roboto", "Noto Sans", "Arial", "Helvetica" }, 48); } catch { }
            if (f == null) { try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { } }
            return f;
        }

        // ---------------- layout helpers ----------------
        public static RectTransform Node(string name, Transform parent)
        {
            var g = new GameObject(name, typeof(RectTransform));
            g.transform.SetParent(parent, false);
            return (RectTransform)g.transform;
        }

        public static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        }

        public static Image Img(Transform parent, string name, Sprite s, Color c, Vector2 size, Vector2 pos, bool raycast = false)
        {
            var rt = Node(name, parent);
            var im = rt.gameObject.AddComponent<Image>();
            im.sprite = s; im.color = c; im.raycastTarget = raycast;
            if (s == Rounded) im.type = Image.Type.Sliced;
            rt.sizeDelta = size; rt.anchoredPosition = pos;
            return im;
        }

        public static Text Label(Transform parent, string text, int size, Color c, Vector2 pos, Vector2 box,
            FontStyle style = FontStyle.Bold, bool wrap = false, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var rt = Node("Text", parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = UiFont; t.text = text; t.fontSize = size; t.color = c; t.fontStyle = style;
            t.alignment = anchor; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 16; t.resizeTextMaxSize = size;
            rt.sizeDelta = box; rt.anchoredPosition = pos;
            return t;
        }

        public static Button Btn(Transform parent, string label, Vector2 pos, Vector2 size, Color bg, UnityAction click, int fontSize = 48)
        {
            var im = Img(parent, "Btn", Rounded, bg, size, pos, true);
            var b = im.gameObject.AddComponent<Button>();
            b.targetGraphic = im;
            var cb = b.colors;
            cb.normalColor = Color.white; cb.highlightedColor = Color.white;
            cb.selectedColor = Color.white; cb.pressedColor = new Color(0.78f, 0.78f, 0.78f);
            cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
            b.colors = cb;
            b.onClick.AddListener(() => { AudioManager.Click(); if (click != null) click(); });
            if (!string.IsNullOrEmpty(label)) Label(im.transform, label, fontSize, Color.white, Vector2.zero, size);
            return b;
        }

        public static LocText LocLabel(Transform parent, string key, int size, Color c, Vector2 pos, Vector2 box,
            bool upper = false, FontStyle style = FontStyle.Bold)
        {
            var t = Label(parent, "", size, c, pos, box, style);
            var lt = t.gameObject.AddComponent<LocText>();
            lt.upper = upper; lt.Set(key);
            return lt;
        }

        public static Button LocBtn(Transform parent, string key, Vector2 pos, Vector2 size, Color bg, UnityAction click, int fontSize = 48)
        {
            var b = Btn(parent, null, pos, size, bg, click, fontSize);
            LocLabel(b.transform, key, fontSize, Color.white, Vector2.zero, size - new Vector2(30, 10), true);
            return b;
        }

        public static Slider Slide(Transform parent, Vector2 pos, Vector2 size, float value, UnityAction<float> onChange)
        {
            var root = Node("Slider", parent);
            root.sizeDelta = size; root.anchoredPosition = pos;

            var bg = Node("Background", root);
            bg.anchorMin = new Vector2(0, 0.3f); bg.anchorMax = new Vector2(1, 0.7f);
            bg.offsetMin = bg.offsetMax = Vector2.zero;
            var bgImg = bg.gameObject.AddComponent<Image>();
            bgImg.sprite = Rounded; bgImg.type = Image.Type.Sliced; bgImg.color = new Color(0.85f, 0.78f, 0.70f);

            var fillArea = Node("Fill Area", root);
            fillArea.anchorMin = new Vector2(0, 0.3f); fillArea.anchorMax = new Vector2(1, 0.7f);
            fillArea.offsetMin = new Vector2(10, 0); fillArea.offsetMax = new Vector2(-10, 0);
            var fill = Node("Fill", fillArea);
            fill.anchorMin = Vector2.zero; fill.anchorMax = new Vector2(value, 1);
            fill.offsetMin = fill.offsetMax = Vector2.zero;
            var fillImg = fill.gameObject.AddComponent<Image>();
            fillImg.sprite = Rounded; fillImg.type = Image.Type.Sliced; fillImg.color = Caramel;

            var handleArea = Node("Handle Slide Area", root);
            Stretch(handleArea);
            handleArea.offsetMin = new Vector2(40, 0); handleArea.offsetMax = new Vector2(-40, 0);
            var handle = Node("Handle", handleArea);
            handle.sizeDelta = new Vector2(80, 80);
            var hImg = handle.gameObject.AddComponent<Image>();
            hImg.sprite = Circle; hImg.color = Espresso;

            var s = root.gameObject.AddComponent<Slider>();
            s.fillRect = fill; s.handleRect = handle; s.targetGraphic = hImg;
            s.direction = Slider.Direction.LeftToRight;
            s.minValue = 0f; s.maxValue = 1f; s.value = value;
            if (onChange != null) s.onValueChanged.AddListener(onChange);
            return s;
        }

        // ---------------- procedural sprites ----------------
        static Texture2D NewTex(int w, int h)
        {
            return new Texture2D(w, h, TextureFormat.RGBA32, false)
            { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        }

        static Sprite MakeCircle()
        {
            int n = 256; var t = NewTex(n, n); var px = new Color32[n * n]; float c = (n - 1) / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(c - d + 0.5f);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            t.SetPixels32(px); t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        }

        static Sprite MakeRounded()
        {
            int n = 96; float r = 40f; var t = NewTex(n, n); var px = new Color32[n * n]; float c = (n - 1) / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = Mathf.Max(Mathf.Abs(x - c) - (c - r), 0f);
                    float dy = Mathf.Max(Mathf.Abs(y - c) - (c - r), 0f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy) - r;
                    float a = Mathf.Clamp01(0.5f - d);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            t.SetPixels32(px); t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(44, 44, 44, 44));
        }

        static bool InPoly(Vector2[] p, float x, float y)
        {
            bool c = false;
            for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
                if (((p[i].y > y) != (p[j].y > y)) &&
                    (x < (p[j].x - p[i].x) * (y - p[i].y) / (p[j].y - p[i].y) + p[i].x)) c = !c;
            return c;
        }

        static Sprite MakeStar()
        {
            int n = 256; var t = NewTex(n, n); var px = new Color32[n * n];
            var pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float ang = (90f + i * 36f) * Mathf.Deg2Rad;
                float rad = (i % 2 == 0) ? 120f : 50f;
                pts[i] = new Vector2(128f + Mathf.Cos(ang) * rad, 124f + Mathf.Sin(ang) * rad);
            }
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int hit = 0;
                    for (int sy = 0; sy < 3; sy++)
                        for (int sx = 0; sx < 3; sx++)
                            if (InPoly(pts, x + (sx + 0.5f) / 3f, y + (sy + 0.5f) / 3f)) hit++;
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(hit / 9f * 255f));
                }
            t.SetPixels32(px); t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        }

        // Tilted milk pitcher, spout/mouth at PitcherTip (sprite pivot is set to the tip).
        static Sprite MakePitcher()
        {
            int n = (int)PitcherTexSize; var t = NewTex(n, n); var px = new Color32[n * n];
            float ax = Mathf.Cos(50f * Mathf.Deg2Rad), ay = Mathf.Sin(50f * Mathf.Deg2Rad);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = x - PitcherTip.x, dy = y - PitcherTip.y;
                    float u = dx * ax + dy * ay, v = -dx * ay + dy * ax;
                    float hw = 70f - 0.12f * u;
                    float edge = Mathf.Min(hw - Mathf.Abs(v), Mathf.Min(u + 0f, 210f - u));
                    float a = Mathf.Clamp01(edge * 0.6f + 0.5f);
                    if (a <= 0f) { px[y * n + x] = new Color32(0, 0, 0, 0); continue; }
                    Color col = new Color(0.82f, 0.84f, 0.87f);
                    if (Mathf.Abs(v) < hw * 0.18f && u > 12f) col = new Color(0.95f, 0.96f, 0.98f);
                    if (Mathf.Abs(v) > hw - 6f) col = new Color(0.62f, 0.64f, 0.68f);
                    if (u < 10f) col = new Color(0.45f, 0.47f, 0.52f);
                    col.a = a;
                    px[y * n + x] = col;
                }
            t.SetPixels32(px); t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(PitcherTip.x / n, PitcherTip.y / n), 100f);
        }
    }
}
