using System.Text.RegularExpressions;

namespace ElysianSongAutoPoster.Helpers
{
    public static class Sanitizer
    {
        public static string SanitizeSongName(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            string pattern = @"\([^)]*\)";
            string result = Regex.Replace(input, pattern, "").Trim();

            return result;
        }
    }
}
