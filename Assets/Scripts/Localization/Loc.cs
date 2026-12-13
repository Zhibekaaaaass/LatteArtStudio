using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LatteArt
{
    /// <summary>Owner: Nurzhanuly Arman. UI languages: 0 = English, 1 = Russian, 2 = Kazakh.</summary>
    public static class Loc
    {
        public const int English = 0, Russian = 1, Kazakh = 2;
        public static readonly string[] LangNames = { "English", "Русский", "Қазақша" };
        public static int Lang { get; private set; }
        public static event Action Changed;
        static Dictionary<string, string[]> D;

        public static void Init()
        {
            Lang = Mathf.Clamp(SaveSystem.Data.lang, 0, 2);
        }

        public static void Set(int lang)
        {
            Lang = Mathf.Clamp(lang, 0, 2);
            SaveSystem.Data.lang = Lang;
            SaveSystem.Save();
            if (Changed != null) Changed();
        }

        public static string T(string key, params object[] args)
        {
            if (string.IsNullOrEmpty(key)) return "";
            if (D == null) Build();
            string[] v;
            if (!D.TryGetValue(key, out v)) return key;
            string s = v[Lang];
            if (args != null && args.Length > 0) { try { s = string.Format(s, args); } catch (FormatException) { } }
            return s;
        }

        static void A(string key, string en, string ru, string kz) { D[key] = new[] { en, ru, kz }; }

        static void Build()
        {
            D = new Dictionary<string, string[]>();
            A("title1", "LATTE ART", "ЛАТТЕ-АРТ", "ЛАТТЕ-АРТ");
            A("title2", "STUDIO", "СТУДИЯ", "СТУДИЯСЫ");
            A("play", "PLAY", "ИГРАТЬ", "ОЙНАУ");
            A("settings", "SETTINGS", "НАСТРОЙКИ", "БАПТАУЛАР");
            A("quit", "QUIT", "ВЫХОД", "ШЫҒУ");
            A("select_level", "SELECT LEVEL", "ВЫБОР УРОВНЯ", "ДЕҢГЕЙДІ ТАҢДАҢЫЗ");
            A("stars_total", "Stars: {0} / {1}", "Звёзды: {0} / {1}", "Жұлдыздар: {0} / {1}");
            A("back", "BACK", "НАЗАД", "АРТҚА");
            A("locked", "LOCKED", "ЗАКРЫТО", "ЖАБЫҚ");
            A("music", "Music", "Музыка", "Музыка");
            A("sfx", "Sound effects", "Звуковые эффекты", "Дыбыс әсерлері");
            A("language", "Language", "Язык", "Тіл");
            A("reset", "RESET PROGRESS", "СБРОСИТЬ ПРОГРЕСС", "ПРОГРЕСТІ ӨШІРУ");
            A("reset_confirm", "TAP AGAIN TO CONFIRM", "НАЖМИТЕ ЕЩЁ РАЗ", "ҚАЙТА БАСЫҢЫЗ");
            A("reset_done", "PROGRESS RESET", "ПРОГРЕСС СБРОШЕН", "ПРОГРЕСС ӨШІРІЛДІ");
            A("menu", "MENU", "МЕНЮ", "МӘЗІР");
            A("pause", "PAUSE", "ПАУЗА", "ПАУЗА");
            A("resume", "RESUME", "ПРОДОЛЖИТЬ", "ЖАЛҒАСТЫРУ");
            A("retry", "RETRY", "ЗАНОВО", "ҚАЙТА");
            A("levels", "LEVELS", "УРОВНИ", "ДЕҢГЕЙЛЕР");
            A("next", "NEXT", "ДАЛЕЕ", "КЕЛЕСІ");
            A("finish", "FINISH", "ГОТОВО", "ДАЙЫН");
            A("milk", "MILK", "МОЛОКО", "СҮТ");
            A("hint", "Trace the golden outline. Slow = wide, fast = thin.",
                "Ведите по золотому контуру. Медленно = широко, быстро = тонко.",
                "Алтын контур бойымен жүргізіңіз. Баяу = жуан, жылдам = жіңішке.");
            A("win_1", "NICE!", "ХОРОШО!", "ЖАҚСЫ!");
            A("win_2", "GREAT!", "ОТЛИЧНО!", "ТАМАША!");
            A("win_3", "PERFECT!", "ИДЕАЛЬНО!", "ЕРЕКШЕ!");
            A("lose_title", "TRY AGAIN", "ПОПРОБУЙ СНОВА", "ҚАЙТА КӨР");
            A("level_win", "LEVEL COMPLETE", "УРОВЕНЬ ПРОЙДЕН", "ДЕҢГЕЙ ӨТІЛДІ");
            A("level_fail", "LEVEL FAILED", "УРОВЕНЬ НЕ ПРОЙДЕН", "ДЕҢГЕЙ ӨТІЛМЕДІ");
            A("need_pass", "Need score {0} to pass", "Нужно {0} очков для прохождения", "Өту үшін {0} ұпай керек");
            A("score", "Score  {0}", "Счёт  {0}", "Ұпай  {0}");
            A("cov", "Coverage {0}%    Overflow {1}%", "Покрытие {0}%    Перелив {1}%", "Қамту {0}%    Асып кету {1}%");
            A("best", "Best: {0}", "Рекорд: {0}", "Рекорд: {0}");
            A("new_best", "NEW BEST!", "НОВЫЙ РЕКОРД!", "ЖАҢА РЕКОРД!");
            A("pat_0", "Classic Heart", "Классическое сердце", "Классикалық жүрек");
            A("pat_1", "Double Heart", "Двойное сердце", "Қос жүрек");
            A("pat_2", "Tulip", "Тюльпан", "Қызғалдақ");
            A("pat_3", "Tulip Trio", "Три тюльпана", "Үш қызғалдақ");
            A("pat_4", "Rosetta", "Розетта", "Розетта");
            A("pat_5", "Fern Rosetta", "Розетта-папоротник", "Жапырақты розетта");
            A("pat_6", "Blossom", "Цветок", "Гүл");
            A("pat_7", "Butterfly", "Бабочка", "Көбелек");
            A("pat_8", "Heart Rosetta", "Сердце-розетта", "Жүрек-розетта");
        }
    }

    /// <summary>Put on a UI Text: it re-translates itself when the language changes.</summary>
    public class LocText : MonoBehaviour
    {
        public string key;
        public bool upper;
        public object[] args;
        Text t;

        void OnEnable() { Loc.Changed += Refresh; Refresh(); }
        void OnDisable() { Loc.Changed -= Refresh; }

        public void Set(string k, params object[] a) { key = k; args = a; Refresh(); }

        public void Refresh()
        {
            if (t == null) t = GetComponent<Text>();
            if (t == null || string.IsNullOrEmpty(key)) return;
            string s = Loc.T(key, args);
            t.text = upper ? s.ToUpperInvariant() : s;
        }
    }
}
