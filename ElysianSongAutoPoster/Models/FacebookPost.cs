namespace ElysianSongAutoPoster.Models
{
    public class FacebookPost
    {
        public required string Message { get; set; }
        public string? Link { get; set; }
        public string? ImageUrl { get; set; }
    }
}
