using ElysianSongAutoPoster.Entities;
using ElysianSongAutoPoster.Helpers;
using ElysianSongAutoPoster.Services.AzureStorage;
using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ElysianSongAutoPoster.Services.YouTube
{
    public class LocalYouTubeService : ILocalYouTubeService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<LocalYouTubeService> _logger;
        private readonly IAzureTableService _azureTableService;
        private readonly YouTubeService _youtubeService;

        public LocalYouTubeService(IAzureTableService azureTableService, IConfiguration configuration, ILogger<LocalYouTubeService> logger)
        {
            _azureTableService = azureTableService;
            _configuration = configuration;
            _logger = logger;
            _youtubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = _configuration["YouTube:ApiKey"],
                ApplicationName = _configuration["YouTube:ApplicationName"]
            });
        }

        public async Task<List<Song>> GetNewPlaylistSongsAsync()
        {
            var songsInTable = await this._azureTableService.GetAllSongsAsync();
            var songsInPlaylist = await this.GetPlaylistSongsAsync();
            var newSongs = songsInPlaylist.Where(playlistSong => !songsInTable.Any(tableSong => tableSong.SongName == playlistSong.SongName && tableSong.Artist == playlistSong.Artist)).ToList();

            _logger.LogInformation("New songs count: {count}", newSongs.Count);

            return newSongs;
        }

        public async Task<List<Song>> GetPlaylistSongsAsync()
        {
            _logger.LogInformation("Getting songs from playlist started");

            _ = long.TryParse(_configuration["YouTube:MaxResults"], out long maxResult);

            if (maxResult <= 0)
            {
                maxResult = 50;
            }

            var songs = new List<Song>();
            var songAndArtist = new string[2];
            var nextPageToken = string.Empty;

            while (nextPageToken != null)
            {
                var playlistItemsListRequest = this._youtubeService.PlaylistItems.List("snippet");

                playlistItemsListRequest.PlaylistId = _configuration["YouTube:PlaylistId"];
                playlistItemsListRequest.MaxResults = maxResult;
                playlistItemsListRequest.PageToken = nextPageToken;

                var playlistItemsListResponse = await playlistItemsListRequest.ExecuteAsync();

                foreach (var item in playlistItemsListResponse.Items)
                {
                    if (item.Snippet.Description.IndexOf("\n\n") > 0)
                    {
                        songAndArtist = item?.Snippet.Description.Split("\n\n")?[1].Split('\u00B7', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                    }
                    else
                    {
                        songAndArtist = item?.Snippet.Title.Split("-", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                    }

                    songs.Add(new Song
                    {
                        SongName = (Sanitizer.SanitizeSongName(item?.Snippet?.Title) ?? ""),
                        Artist = (songAndArtist?[1] ?? ""),
                        VideoId = item?.Snippet?.ResourceId?.VideoId ?? "",
                        PublishedAt = CommonHelper.ParseDateTime(item?.Snippet?.PublishedAtRaw)
                    });
                }

                nextPageToken = playlistItemsListResponse.NextPageToken;
            }



            _logger.LogInformation("Getting songs from playlist completed");

            return songs;
        }
    }
}
