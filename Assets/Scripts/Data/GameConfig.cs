using UnityEngine;

namespace LatteArt
{
    /// <summary>Data asset: global tuning + ordered list of levels (difficulty curve).
    /// Loaded from Resources/GameConfig. If the asset is missing, defaults are generated in memory (and a warning is logged).</summary>
    [CreateAssetMenu(menuName = "Latte Art/Game Config", fileName = "GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Brush (cup units, cup radius = 1)")]
        public float brushMax = 0.115f;        // slow pour
        public float brushMin = 0.04f;         // fast pour
        public float speedForThinBrush = 1.8f; // cup units per second at which the brush is thinnest
        public float poolingBonus = 0.05f;     // extra radius when finger stays still
        public float poolingStillSpeed = 0.2f; // below this speed the milk pools
        public float poolingRamp = 1.2f;       // how fast pooling grows (1/second)
        [Header("Scoring")]
        public float spillPenalty = 0.6f;      // score = overlap / (target + penalty * overflow)
        [Header("Levels (in order)")]
        public LevelData[] levels;

        static GameConfig inst;
        public static GameConfig Instance
        {
            get { if (inst == null) inst = Load(); return inst; }
        }

        static GameConfig Load()
        {
            var c = Resources.Load<GameConfig>("GameConfig");
            if (c == null || c.levels == null || c.levels.Length == 0)
            {
                Debug.LogWarning("GameConfig asset not found in Resources. Run menu Latte Art > 3. Create Data Assets. Using built-in defaults.");
                c = CreateDefault();
            }
            return c;
        }

        /// <summary>Single source of default numbers (used for the fallback and by the editor asset generator).</summary>
        public static LevelData[] DefaultLevels()
        {
            float[] sec = { 22, 22, 20, 20, 18, 18, 18, 17, 16 };
            var arr = new LevelData[sec.Length];
            for (int i = 0; i < arr.Length; i++)
                arr[i] = LevelData.Make((PatternType)i, sec[i], 32f + i * 2f, 55f + i * 2.5f, Mathf.Min(86f, 76f + i * 1.4f));
            return arr;
        }

        public static GameConfig CreateDefault()
        {
            var c = CreateInstance<GameConfig>();
            c.levels = DefaultLevels();
            return c;
        }
    }
}
