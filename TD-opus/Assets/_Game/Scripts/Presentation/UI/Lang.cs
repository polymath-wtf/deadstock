using System;
using System.Globalization;
using UnityEngine;

namespace TD.Presentation
{
    /// <summary>
    /// Language of the player. The Russian text in the code and in the data assets is the key, the English one is in English.cs.
    /// The choice is a preference of this computer, it does not belong to the campaign progress.
    /// </summary>
    public static class Lang
    {
        const string Key = "td.language";

        public static bool English { get; private set; } = true;

        /// <summary>Fractions have a point in English and a comma in Russian, whatever the settings of the computer are.</summary>
        static readonly CultureInfo Comma = new CultureInfo("") { NumberFormat = { NumberDecimalSeparator = ",", PercentDecimalSeparator = "," } };
        public static CultureInfo Numbers => English ? CultureInfo.InvariantCulture : Comma;

        public static void Load() => English = PlayerPrefs.GetString(Key, "en") != "ru";

        public static void Set(bool english)
        {
            PlayerPrefs.SetString(Key, english ? "en" : "ru");
            PlayerPrefs.Save();
            English = english;
        }

        /// <summary>A text without a translation stays as it is, so an already translated one can pass twice.</summary>
        public static string T(this string text) => English && !string.IsNullOrEmpty(text) && EnglishTexts.Table.TryGetValue(text, out string english) ? english : text;

        /// <summary>A sentence with values: "Откат {0:0.#} с" is its key. Values that are texts are translated too.</summary>
        public static string F(FormattableString text)
        {
            object[] values = text.GetArguments();
            for (int i = 0; i < values.Length; i++) if (values[i] is string s) values[i] = s.T();
            return string.Format(Numbers, text.Format.T(), values);
        }
    }
}
