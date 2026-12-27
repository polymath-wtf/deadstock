namespace TD.Shared
{
    /// <summary>Where saves live. Local now, Supabase in stage 4. The game does not know which one it uses.</summary>
    public interface ISaveStorage
    {
        bool TryLoad(string key, out string json);
        void Save(string key, string json);
        void Delete(string key);
    }
}
