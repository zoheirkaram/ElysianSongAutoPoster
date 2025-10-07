namespace ElysianSongAutoPoster.Responses
{
    internal class UnsplashResponse
    {
        public class UnsplashImage
        {
            public required string Id { get; set; }
            public string Slug { get; set; }
            public int Width { get; set; }
            public int Height { get; set; }
            public string Color { get; set; } = "";
            public object Description { get; set; } = "";
            public string Alt_description { get; set; } = "";
            public Urls? Urls { get; set; }
            public Links? Links { get; set; }
        }

        public class Urls
        {
            public required string Raw { get; set; }
            public required string Full { get; set; }
            public required string Regular { get; set; }
            public required string Small { get; set; }
            public required string Thumb { get; set; }
            public required string Small_s3 { get; set; }
        }

        public class Links
        {
            public required string Self { get; set; }
            public required string Html { get; set; }
            public required string Download { get; set; }
            public required string Download_location { get; set; }
        }
    }
}
