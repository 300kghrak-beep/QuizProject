namespace Player
{
    using System.Text.Json;

    public static class PlayerResults
    {
        public static List<Result> results = [];
        public static string path { get; } = Path.Combine(AppContext.BaseDirectory, "Results", "results.json"); 

        public static void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            
            string jsonToSave = JsonSerializer.Serialize(results);

            File.WriteAllText(path, jsonToSave);
        }

        public static void Load()
        {
            if (!File.Exists(path))
            {
                return;
            }
            
            List<Result> loaded = JsonSerializer.Deserialize<List<Result>>(File.ReadAllText(path))! ?? [];
            
            if (loaded.Count == 0) return;
            
            results.Clear();
            results.AddRange(loaded);
        }

        public static void AddResult(Result result)
        {
            results.Add(result);
        }
    }
}
