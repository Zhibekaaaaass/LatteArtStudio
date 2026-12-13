using UnityEngine;

namespace LatteArt
{
    public struct EvalResult { public float score, coverage, spill; }

    /// <summary>
    /// Owner: Zhaylaubayev Mansur (drawing) + Tangyt Zhibek (EvaluateS).
    /// CPU texture painter: coffee surface, milk painting, target outline, scoring.
    /// </summary>
    public class LatteCanvas
    {
        public const int N = 256;
        public readonly Texture2D CoffeeTex, TargetTex;

        readonly float[] milk = new float[N * N];
        readonly Color32[] baseCol = new Color32[N * N];
        readonly Color32[] pix = new Color32[N * N];
        readonly Color32[] tpix = new Color32[N * N];
        readonly bool[] paintable = new bool[N * N];
        readonly bool[] target = new bool[N * N];
        int targetCount;
        static readonly Color32 MilkCol = new Color32(251, 245, 233, 255);

        static Texture2D NewTex()
        {
            return new Texture2D(N, N, TextureFormat.RGBA32, false)
            { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        }

        public LatteCanvas()
        {
            CoffeeTex = NewTex();
            TargetTex = NewTex();
            float c = (N - 1) / 2f;
            float seed = Random.value * 100f;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int i = y * N + x;
                    float nx = (x - c) / c, ny = (y - c) / c;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    paintable[i] = d <= 0.97f;
                    float a = Mathf.Clamp01((1f - d) * c + 0.5f);
                    float t = Mathf.Pow(Mathf.Clamp01(d), 1.6f);
                    float n = Mathf.PerlinNoise(seed + x * 0.045f, seed + y * 0.045f) - 0.5f;
                    Color col = Color.Lerp(new Color(0.74f, 0.46f, 0.24f), new Color(0.33f, 0.18f, 0.09f), t);
                    col += new Color(n, n, n, 0f) * 0.12f;
                    col.a = a;
                    baseCol[i] = col;
                }
            Clear();
            Apply();
        }

        public void Clear()
        {
            System.Array.Clear(milk, 0, milk.Length);
            System.Array.Copy(baseCol, pix, pix.Length);
        }

        public void Apply()
        {
            CoffeeTex.SetPixels32(pix);
            CoffeeTex.Apply(false);
        }

        bool T(int x, int y) { return x >= 0 && y >= 0 && x < N && y < N && target[y * N + x]; }

        public void SetPattern(Pattern p)
        {
            float c = (N - 1) / 2f;
            targetCount = 0;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int i = y * N + x;
                    bool t = paintable[i] && p.Contains((x - c) / c, (y - c) / c);
                    target[i] = t;
                    if (t) targetCount++;
                }
            var gold = new Color32(255, 206, 70, 240);
            var faint = new Color32(255, 255, 255, 34);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int i = y * N + x;
                    if (!target[i]) { tpix[i] = new Color32(0, 0, 0, 0); continue; }
                    bool edge = !T(x - 3, y) || !T(x + 3, y) || !T(x, y - 3) || !T(x, y + 3);
                    tpix[i] = edge ? gold : faint;
                }
            TargetTex.SetPixels32(tpix);
            TargetTex.Apply(false);
        }

        /// <summary>Menu decoration: shows the pattern already poured.</summary>
        public void ShowPatternArt(Pattern p)
        {
            SetPattern(p);
            Clear();
            for (int i = 0; i < pix.Length; i++) if (target[i]) { milk[i] = 1f; pix[i] = MilkCol; }
            Apply();
        }

        /// <summary>Paint a soft milk blob. center in cup space (-1..1), r in cup units.</summary>
        public void Stamp(Vector2 center, float r)
        {
            float half = (N - 1) * 0.5f;
            float px = (center.x + 1f) * half, py = (center.y + 1f) * half;
            float rp = r * half;
            int ri = Mathf.CeilToInt(rp) + 1;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(px) - ri), x1 = Mathf.Min(N - 1, Mathf.CeilToInt(px) + ri);
            int y0 = Mathf.Max(0, Mathf.FloorToInt(py) - ri), y1 = Mathf.Min(N - 1, Mathf.CeilToInt(py) + ri);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    int i = y * N + x;
                    if (!paintable[i]) continue;
                    float dx = x - px, dy = y - py;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > rp) continue;
                    float a = Mathf.Clamp01((rp - d) / (rp * 0.4f));
                    if (a > milk[i])
                    {
                        milk[i] = a;
                        pix[i] = Color32.Lerp(baseCol[i], MilkCol, a);
                    }
                }
        }

        /// <summary>score = overlap / (target + spillPenalty * overflow). 100 = perfect fill without overflow.</summary>
        public EvalResult Evaluate(float spillPenalty)
        {
            int inter = 0, spill = 0;
            for (int i = 0; i < milk.Length; i++)
                if (milk[i] > 0.5f) { if (target[i]) inter++; else spill++; }
            float tc = Mathf.Max(1, targetCount);
            return new EvalResult
            {
                score = Mathf.Clamp(100f * inter / (tc + spillPenalty * spill), 0f, 100f),
                coverage = 100f * inter / tc,
                spill = 100f * spill / tc
            };
        }
    }
}
