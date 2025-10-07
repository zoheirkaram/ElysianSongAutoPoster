using ElysianSongAutoPoster.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;
using System.Text;


namespace ElysianSongAutoPoster.Services.OpenAI
{
    public class OpenAIService : IOpenAIService, IAsyncDisposable
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<OpenAIService> _logger;
        private readonly ChatClient _chatClient;

        private readonly string[] tones =
        {
            "warm and poetic",
            "moody and reflective",
            "vivid and expressive",
            "emotional and atmospheric",
            "gentle and soulful",
            "introspective and thoughtful",
            "energetic and uplifting",
            "playful and whimsical",
            "nostalgic and dreamy",
        };

        public OpenAIService(
            ChatClient chatClient,
            ILogger<OpenAIService> logger,
            IConfiguration configuration
        )
        {
            _chatClient = chatClient;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<string> GetSongChatCompletion(Song song)
        {

            _logger.LogInformation("Get ChatGPT completion started");

            var tone = tones[new Random().Next(0, tones.Length)];

            _logger.LogInformation($"Generating a {tone} review for the song '{song.SongName}' by {song.Artist}.");

            var prompt = new StringBuilder()
                .Append("You're a music critic and creative AI assistant.")
                .Append($"You will be given a song name and artist, Even if the song isn't widely known, give a {tones[new Random().Next(0, tones.Length)]} review of the track.")
                .Append("Without a title, just a review with some emojis ready for a facebook post.")
                .Append("Make sure to include the song name and artist in the review.")
                .Append($"Review:  Song: '{song.SongName}' by {song.Artist}.");

            ChatCompletion completion = await _chatClient.CompleteChatAsync(prompt.ToString());

            if (completion == null || completion.Content == null || completion.Content.Count == 0)
            {
                _logger.LogError("ChatGPT did not return a valid response.");

                throw new Exception("ChatGPT did not return a valid response.");
            }

            _logger.LogInformation("Get ChatGPT completion finished");

            return completion.Content[0].Text;
        }

        public async ValueTask DisposeAsync()
        {
            if (_chatClient is IAsyncDisposable disposableClient)
            {
                await disposableClient.DisposeAsync();
            }
        }

        public async Task<string> GetChatCompletion(string message)
        {
            _logger.LogInformation("Get ChatGPT completion started");

            var prompt = new StringBuilder()
                .Append("You're a creative AI assistant.")
                .Append("You will be given a message, make it more appealing and add some emojis to it.")
                .Append("just the message ready for a facebook post, no extras")
                .Append($"Message: {message}");

            ChatCompletion completion = await _chatClient.CompleteChatAsync(prompt.ToString());

            if (completion == null || completion.Content == null || completion.Content.Count == 0)
            {
                _logger.LogError("ChatGPT did not return a valid response.");

                throw new Exception("ChatGPT did not return a valid response.");
            }

            _logger.LogInformation("Get ChatGPT completion finished");

            return completion.Content[0].Text;
        }
    }
}
