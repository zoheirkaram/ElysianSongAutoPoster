using ElysianSongAutoPoster.Entities;

namespace ElysianSongAutoPoster.Services.YouTube
{
    public interface ILocalYouTubeService
    {
        Task<List<Song>> GetPlaylistSongsAsync();
        Task<List<Song>> GetNewPlaylistSongsAsync();
    }
}
