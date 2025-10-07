using Azure.Data.Tables;
using ElysianSongAutoPoster.Entities;
using ElysianSongAutoPoster.Helpers;
using ElysianSongAutoPoster.Responses;
using Microsoft.Extensions.Logging;

namespace ElysianSongAutoPoster.Services.AzureStorage
{
    public class AzureTableService : IAzureTableService, IAsyncDisposable
    {
        private readonly TableClient _tableClient;
        private readonly ILogger<AzureTableService> _logger;

        public AzureTableService(TableServiceClient tableServiceClient, ILogger<AzureTableService> logger)
        {
            _tableClient = tableServiceClient.GetTableClient("PlaylistSongs");
            _logger = logger;
        }

        public async Task<bool> AddSongAsync(Song song)
        {
            var localSong = new Song
            {
                SongName = song.SongName,
                Artist = song.Artist,
                VideoId = song.VideoId
            };

            var response = await this._tableClient.AddEntityAsync<Song>(localSong);

            if (response.Status == 204)
            {
                _logger.LogInformation("Song added to Azure Table Storage", localSong.GetObjectkeyValues<Song>());

                return true;
            }
            else
            {
                _logger.LogError("Failed to add song to Azure Table Storage", localSong.GetObjectkeyValues<Song>());

                return false;
            }
        }

        public async Task<List<SongResponse>> GetAllSongsAsync()
        {
            var songList = new List<SongResponse>();
            var songs = this._tableClient.QueryAsync<Song>(filter: "", cancellationToken: default);

            await foreach (var song in songs)
            {
                var songResponse = new SongResponse
                {
                    SongName = song.SongName,
                    Artist = song.Artist
                };

                songList.Add(songResponse);
            }

            _logger.LogInformation($"Songs found in Azure Table Storage = {songList.Count}");

            return songList;
        }

        public async ValueTask DisposeAsync()
        {
            if (_tableClient is IAsyncDisposable disposableClient)
            {
                await disposableClient.DisposeAsync();
            }
        }
    }
}
