namespace ElysianSongAutoPoster.Helpers
{
    public static class Reflections
    {
        public static string[] GetObjectkeyValues<T>(this T obj) where T : class
        {
            return [.. obj.GetType().GetProperties().Select(s => $"{s.Name}: {s.GetValue(obj) ?? "N/A"}")];
        }
    }
}
