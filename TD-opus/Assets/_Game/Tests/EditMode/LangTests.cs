using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TD.Presentation;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TD.Tests.EditMode
{
    /// <summary>A new Russian text without a translation or a sign without a glyph fails here, not on the screen of a player.</summary>
    public sealed class LangTests
    {
        const string Root = "Assets/_Game/";
        static readonly Regex Russian = new Regex("[А-Яа-яЁё]");
        static readonly Regex Holes = new Regex(@"\{[^}]*\}");

        [Test]
        public void EveryTextOfTheCode_IsTranslated()
        {
            string[] files = Directory.GetFiles(Root + "Scripts/Presentation/UI", "*.cs").Concat(Directory.GetFiles(Root + "Scripts/App", "*.cs"))
                .Where(f => !f.EndsWith("English.cs")).ToArray();
            var found = new List<string>();
            foreach (string f in files)
                foreach (string line in File.ReadAllLines(f)) Literals(line, found);
            string[] keys = found.Where(k => Russian.IsMatch(k)).Distinct().ToArray();
            Assert.Greater(keys.Length, 200, "the search for texts is broken");
            Assert.IsEmpty(keys.Where(k => !EnglishTexts.Table.ContainsKey(k)));
        }

        [Test]
        public void EveryTextOfTheData_IsTranslated()
        {
            var missing = new List<string>();
            int count = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { Root + "Data" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("Blockout")) continue;
                SerializedProperty p = new SerializedObject(AssetDatabase.LoadMainAssetAtPath(path)).GetIterator();
                while (p.Next(true))
                {
                    if (p.propertyType != SerializedPropertyType.String || !Russian.IsMatch(p.stringValue)) continue;
                    count++;
                    if (!EnglishTexts.Table.ContainsKey(p.stringValue)) missing.Add(path + ": " + p.stringValue);
                }
            }
            Assert.Greater(count, 200, "the search for texts is broken");
            Assert.IsEmpty(missing);
        }

        [Test]
        public void Translation_KeepsTheValuesAndHasNoRussian()
        {
            foreach (KeyValuePair<string, string> t in EnglishTexts.Table)
            {
                Assert.IsFalse(Russian.IsMatch(t.Value), t.Value);
                CollectionAssert.AreEquivalent(Values(t.Key), Values(t.Value), t.Key);
            }
        }

        [TestCase("Rubik.ttf")]
        [TestCase("Shift.ttf")]
        public void Font_HasEverySignOfBothLanguages(string font)
        {
            FontEngine.InitializeFontEngine();
            Assert.AreEqual(FontEngineError.Success, FontEngine.LoadFontFace(Path.GetFullPath(Root + "Art/UI/" + font), 90));
            string all = string.Concat(EnglishTexts.Table.Select(t => Holes.Replace(t.Key + t.Value, ""))) + "0123456789+−×%/.,:()[]★→№";
            char[] missing = all.Distinct().Where(c => c != '\n' && !FontEngine.TryGetGlyphIndex(c, out _)).ToArray();
            Assert.IsEmpty(missing);
        }

        static string[] Values(string text) => Holes.Matches(text).Select(m => m.Value).ToArray();

        /// <summary>Strings of one line. A string with values becomes the same key as FormattableString.Format.</summary>
        static void Literals(string line, List<string> found)
        {
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '/' && i + 1 < line.Length && line[i + 1] == '/') return;
                if (line[i] == '\'') { i = line.IndexOf('\'', i + 2); if (i < 0) return; continue; }
                if (line[i] != '"') continue;
                bool holes = i > 0 && line[i - 1] == '$';
                var key = new StringBuilder();
                int n = 0;
                for (i++; line[i] != '"'; i++)
                {
                    if (line[i] == '\\') { i++; key.Append(line[i] == 'n' ? '\n' : line[i]); continue; }
                    if (!holes || line[i] != '{') { key.Append(line[i]); continue; }
                    int from = i + 1, depth = 0, colon = -1;
                    bool quoted = false;
                    for (i++; depth > 0 || quoted || line[i] != '}'; i++)
                    {
                        char c = line[i];
                        if (c == '"') quoted = !quoted;
                        else if (quoted) continue;
                        else if (c == '(' || c == '[' || c == '{') depth++;
                        else if (c == ')' || c == ']' || c == '}') depth--;
                        else if (c == ':' && depth == 0 && colon < 0) colon = i;
                    }
                    Literals(line.Substring(from, i - from), found);
                    key.Append('{').Append(n++).Append(colon < 0 ? "" : line.Substring(colon, i - colon)).Append('}');
                }
                found.Add(key.ToString());
            }
        }
    }
}
