using ElysianSongAutoPoster.Entities;
using ElysianSongAutoPoster.Responses;

namespace ElysianSongAutoPoster.Services.AzureStorage
{
    public interface IAzureTableService
    {
        Task<List<SongResponse>> GetAllSongsAsync();
        Task<bool> AddSongAsync(Song song);
    }
}
