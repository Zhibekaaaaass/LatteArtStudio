using System;
using System.IO;
using UnityEngine;

namespace LatteArt
{
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int[] stars = new int[SaveSystem.MaxLevels];
        public int[] best = new int[SaveSystem.MaxLevels];
        public float music = 0.6f;
        public float sfx = 0.9f;
        public int lang = -1;   // -1 = not chosen yet
    }

    /// <summary>
    /// Owner: Tangyt Zhibek. JSON save in Application.persistentDataPath/latte_save.json.
    /// Robust: atomic write (tmp file), .bak backup, corrupted file is renamed to .corrupt and the game starts fresh.
    /// Android path: /storage/emulated/0/Android/data/&lt;package&gt;/files/latte_save.json
    /// </summary>
    public static class SaveSystem
    {
        public const int MaxLevels = 16;
        public static SaveData Data { get; private set; }

        public static string FilePath { get { return Path.Combine(Application.persistentDataPath, "latte_save.json"); } }
        static string BackupPath { get { return FilePath + ".bak"; } }

        public static void Load()
        {
            Data = null;
            if (!TryRead(FilePath)) TryRead(BackupPath);
            if (Data == null) Data = new SaveData();
            Sanitize();
            Debug.Log("[Save] file: " + FilePath);
        }

        static bool TryRead(string path)
        {
            try
            {
                if (!File.Exists(path)) return false;
                var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                if (d == null) { Quarantine(path); return false; }
                Data = d;
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Save] broken file, ignoring: " + e.Message);
                Quarantine(path);
                return false;
            }
        }

        static void Quarantine(string path)
        {
            try
            {
                string dst = path + ".corrupt";
                if (File.Exists(dst)) File.Delete(dst);
                File.Move(path, dst);
            }
            catch (Exception) { }
        }

        static void Sanitize()
        {
            if (Data.stars == null) Data.stars = new int[MaxLevels];
            if (Data.best == null) Data.best = new int[MaxLevels];
            if (Data.stars.Length < MaxLevels) Array.Resize(ref Data.stars, MaxLevels);
            if (Data.best.Length < MaxLevels) Array.Resize(ref Data.best, MaxLevels);
            for (int i = 0; i < MaxLevels; i++)
            {
                Data.stars[i] = Mathf.Clamp(Data.stars[i], 0, 3);
                Data.best[i] = Mathf.Clamp(Data.best[i], 0, 100);
            }
            if (float.IsNaN(Data.music)) Data.music = 0.6f;
            if (float.IsNaN(Data.sfx)) Data.sfx = 0.9f;
            Data.music = Mathf.Clamp01(Data.music);
            Data.sfx = Mathf.Clamp01(Data.sfx);
            if (Data.lang < 0 || Data.lang > 2)
                Data.lang = Application.systemLanguage == SystemLanguage.Russian ? Loc.Russian : Loc.English;
        }

        public static void Save()
        {
            try
            {
                string tmp = FilePath + ".tmp";
                File.WriteAllText(tmp, JsonUtility.ToJson(Data));
                if (File.Exists(FilePath)) File.Copy(FilePath, BackupPath, true);
                File.Copy(tmp, FilePath, true);
                File.Delete(tmp);
            }
            catch (Exception e) { Debug.LogWarning("[Save] failed: " + e.Message); }
        }

        public static bool IsUnlocked(int level) { return level <= 0 || Data.stars[level - 1] >= 1; }

        /// <summary>Stores a result; returns true if it is a new best score.</summary>
        public static bool Submit(int level, int stars, int score)
        {
            bool newBest = score > Data.best[level];
            if (newBest) Data.best[level] = score;
            if (stars > Data.stars[level]) Data.stars[level] = stars;
            Save();
            return newBest;
        }

        public static int TotalStars()
        {
            int s = 0;
            for (int i = 0; i < Data.stars.Length; i++) s += Data.stars[i];
            return s;
        }

        public static void ResetProgress()
        {
            var keep = Data;
            Data = new SaveData { music = keep.music, sfx = keep.sfx, lang = keep.lang };
            Save();
        }
    }
}
