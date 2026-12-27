using TD.Shared;
using UnityEngine;

namespace TD.Infrastructure
{
    /// <summary>PlayerPrefs works the same in the Editor, on desktop and in WebGL (IndexedDB).</summary>
    public sealed class LocalSaveStorage : ISaveStorage
    {
        const string Prefix = "td.";

        public bool TryLoad(string key, out string json)
        {
            json = PlayerPrefs.GetString(Prefix + key, null);
            return !string.IsNullOrEmpty(json);
        }

        public void Save(string key, string json)
        {
            PlayerPrefs.SetString(Prefix + key, json);
            PlayerPrefs.Save();
        }

        public void Delete(string key)
        {
            PlayerPrefs.DeleteKey(Prefix + key);
            PlayerPrefs.Save();
        }
    }
}
