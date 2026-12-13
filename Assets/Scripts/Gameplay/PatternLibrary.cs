using System.Collections.Generic;
using UnityEngine;

namespace LatteArt
{
    public delegate bool ShapeFn(float x, float y);

    /// <summary>Geometry only (shape of the latte art). Numbers like milk and star thresholds are in LevelData assets.</summary>
    public class Pattern
    {
        public readonly List<ShapeFn> shapes = new List<ShapeFn>();

        public bool Contains(float x, float y)
        {
            for (int i = 0; i < shapes.Count; i++) if (shapes[i](x, y)) return true;
            return false;
        }
    }

    /// <summary>Owner: Tangyt Zhibek. Pattern geometry. Cup space: x,y in [-1..1], coffee circle radius = 1.</summary>
    public static class PatternLibrary
    {
        static ShapeFn Disc(float cx, float cy, float r)
        {
            return (x, y) => { float dx = x - cx, dy = y - cy; return dx * dx + dy * dy <= r * r; };
        }

        static ShapeFn Ell(float cx, float cy, float rx, float ry, float deg = 0f)
        {
            float c = Mathf.Cos(deg * Mathf.Deg2Rad), s = Mathf.Sin(deg * Mathf.Deg2Rad);
            return (x, y) =>
            {
                float dx = x - cx, dy = y - cy;
                float u = dx * c + dy * s, v = -dx * s + dy * c;
                return (u * u) / (rx * rx) + (v * v) / (ry * ry) <= 1f;
            };
        }

        static ShapeFn Seg(float x1, float y1, float x2, float y2, float r)
        {
            float dx = x2 - x1, dy = y2 - y1, l2 = dx * dx + dy * dy;
            return (x, y) =>
            {
                float t = l2 < 1e-6f ? 0f : Mathf.Clamp01(((x - x1) * dx + (y - y1) * dy) / l2);
                float px = x1 + t * dx - x, py = y1 + t * dy - y;
                return px * px + py * py <= r * r;
            };
        }

        static ShapeFn Tri(float ax, float ay, float bx, float by, float cx, float cy)
        {
            return (x, y) =>
            {
                float d1 = (x - bx) * (ay - by) - (ax - bx) * (y - by);
                float d2 = (x - cx) * (by - cy) - (bx - cx) * (y - cy);
                float d3 = (x - ax) * (cy - ay) - (cx - ax) * (y - ay);
                bool neg = d1 < 0 || d2 < 0 || d3 < 0;
                bool pos = d1 > 0 || d2 > 0 || d3 > 0;
                return !(neg && pos);
            };
        }

        static void Heart(List<ShapeFn> l, float cx, float cy, float s)
        {
            l.Add(Disc(cx - 0.28f * s, cy + 0.15f * s, 0.36f * s));
            l.Add(Disc(cx + 0.28f * s, cy + 0.15f * s, 0.36f * s));
            l.Add(Tri(cx - 0.63f * s, cy + 0.08f * s, cx + 0.63f * s, cy + 0.08f * s, cx, cy - 0.72f * s));
        }

        static void Tulip(List<ShapeFn> l, float cx, float cy, float s)
        {
            l.Add(Ell(cx, cy - 0.18f * s, 0.52f * s, 0.24f * s));
            l.Add(Ell(cx, cy + 0.08f * s, 0.40f * s, 0.20f * s));
            l.Add(Ell(cx, cy + 0.30f * s, 0.26f * s, 0.17f * s));
            l.Add(Tri(cx - 0.12f * s, cy + 0.38f * s, cx + 0.12f * s, cy + 0.38f * s, cx, cy + 0.64f * s));
            l.Add(Seg(cx, cy - 0.72f * s, cx, cy - 0.2f * s, 0.05f * s));
        }

        static void Leaves(List<ShapeFn> l, int n, float y0, float y1, float rx0, float rx1, float ry)
        {
            for (int i = 0; i < n; i++)
            {
                float t = n == 1 ? 0f : i / (float)(n - 1);
                l.Add(Ell(0f, Mathf.Lerp(y0, y1, t), Mathf.Lerp(rx0, rx1, t), ry));
            }
        }

        public static Pattern Get(PatternType type)
        {
            var p = new Pattern();
            var l = p.shapes;
            switch (type)
            {
                case PatternType.Heart:
                    Heart(l, 0f, 0.08f, 1f); break;
                case PatternType.DoubleHeart:
                    Heart(l, 0f, 0.42f, 0.58f); Heart(l, 0f, -0.40f, 0.58f); break;
                case PatternType.Tulip:
                    Tulip(l, 0f, 0.05f, 1f); break;
                case PatternType.TulipTrio:
                    Tulip(l, 0f, 0f, 0.62f); Tulip(l, -0.55f, -0.05f, 0.48f); Tulip(l, 0.55f, -0.05f, 0.48f); break;
                case PatternType.Rosetta:
                    Leaves(l, 6, -0.5f, 0.5f, 0.58f, 0.25f, 0.10f);
                    l.Add(Seg(0f, -0.78f, 0f, 0.70f, 0.05f)); l.Add(Disc(0f, 0.70f, 0.09f)); break;
                case PatternType.FernRosetta:
                    Leaves(l, 9, -0.55f, 0.55f, 0.62f, 0.20f, 0.075f);
                    l.Add(Seg(0f, -0.82f, 0f, 0.72f, 0.045f)); l.Add(Disc(0f, 0.72f, 0.08f)); break;
                case PatternType.Blossom:
                    for (int k = 0; k < 6; k++)
                    {
                        float a = k * 60f;
                        l.Add(Ell(0.42f * Mathf.Cos(a * Mathf.Deg2Rad), 0.42f * Mathf.Sin(a * Mathf.Deg2Rad), 0.27f, 0.15f, a));
                    }
                    l.Add(Disc(0f, 0f, 0.17f)); break;
                case PatternType.Butterfly:
                    l.Add(Ell(0.40f, 0.25f, 0.42f, 0.22f, 30f)); l.Add(Ell(-0.40f, 0.25f, 0.42f, 0.22f, 150f));
                    l.Add(Ell(0.30f, -0.30f, 0.30f, 0.18f, -35f)); l.Add(Ell(-0.30f, -0.30f, 0.30f, 0.18f, -145f));
                    l.Add(Seg(0f, -0.55f, 0f, 0.50f, 0.06f)); break;
                case PatternType.HeartRosetta:
                    Leaves(l, 5, -0.70f, 0.05f, 0.50f, 0.25f, 0.09f);
                    l.Add(Seg(0f, -0.86f, 0f, 0.20f, 0.045f)); Heart(l, 0f, 0.52f, 0.45f); break;
            }
            return p;
        }
    }
}
