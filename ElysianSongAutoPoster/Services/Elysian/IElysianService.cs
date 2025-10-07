using ElysianSongAutoPoster.Entities;

namespace ElysianSongAutoPoster.Services.Elysian
{
    public interface IElysianService
    {
        Task<List<(Song Song, bool Success)>> PostNewSongToFacebookPage();
        Task PostNewMessageToFacebookPage(string message);
        Task PostPhotoWithMessageToFacebookPage();

        Task<string> GetTodaysSongsMessage();
    }
}