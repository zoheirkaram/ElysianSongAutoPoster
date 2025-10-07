using ElysianSongAutoPoster.Entities;

namespace ElysianSongAutoPoster.Services.OpenAI
{
    public interface IOpenAIService
    {
        Task<string> GetSongChatCompletion(Song song);
        Task<string> GetChatCompletion(string message);
    }
}
