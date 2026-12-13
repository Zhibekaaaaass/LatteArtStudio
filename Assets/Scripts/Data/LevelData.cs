using UnityEngine;

namespace LatteArt
{
    public enum PatternType { Heart, DoubleHeart, Tulip, TulipTrio, Rosetta, FernRosetta, Blossom, Butterfly, HeartRosetta }

    /// <summary>Data asset: one level. All balance numbers live here, not in code.
    /// Create via Assets > Create > Latte Art > Level Data, or Latte Art menu > 3. Create Data Assets.</summary>
    [CreateAssetMenu(menuName = "Latte Art/Level Data", fileName = "Level_01")]
    public class LevelData : ScriptableObject
    {
        public PatternType pattern;
        [Tooltip("Milk budget: seconds of pouring. Lower = harder.")]
        [Min(5f)] public float pourSeconds = 20f;
        [Header("Score needed for stars (0-100)")]
        [Range(0, 100)] public float oneStar = 32f;
        [Range(0, 100)] public float twoStars = 55f;
        [Range(0, 100)] public float threeStars = 76f;

        public string NameKey { get { return "pat_" + (int)pattern; } }

        public int StarsFor(float score)
        {
            return score >= threeStars ? 3 : score >= twoStars ? 2 : score >= oneStar ? 1 : 0;
        }

        void OnValidate()
        {
            twoStars = Mathf.Max(twoStars, oneStar);
            threeStars = Mathf.Max(threeStars, twoStars);
        }

        public static LevelData Make(PatternType p, float sec, float s1, float s2, float s3)
        {
            var d = CreateInstance<LevelData>();
            d.pattern = p; d.pourSeconds = sec; d.oneStar = s1; d.twoStars = s2; d.threeStars = s3;
            d.name = "Level_" + ((int)p + 1).ToString("00");
            return d;
        }
    }
}
