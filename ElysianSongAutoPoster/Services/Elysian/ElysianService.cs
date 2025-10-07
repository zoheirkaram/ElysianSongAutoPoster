using ElysianSongAutoPoster.Entities;
using ElysianSongAutoPoster.Enums;
using ElysianSongAutoPoster.Helpers;
using ElysianSongAutoPoster.Models;
using ElysianSongAutoPoster.Services.AzureStorage;
using ElysianSongAutoPoster.Services.Facebook;
using ElysianSongAutoPoster.Services.OpenAI;
using ElysianSongAutoPoster.Services.Usplash;
using ElysianSongAutoPoster.Services.YouTube;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using static ElysianSongAutoPoster.Services.Usplash.Unsplash;

namespace ElysianSongAutoPoster.Services.Elysian
{
    public class ElysianService : IElysianService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ElysianService> _logger;
        private readonly IAzureTableService _azureTableService;
        private readonly ILocalYouTubeService _localYouTubeService;
        private readonly IOpenAIService _openAIService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IFacebookServiceFactory _facebookServiceFactory;

        public ElysianService(
            IConfiguration configuration,
            ILogger<ElysianService> logger,
            IAzureTableService azureTableService, 
            ILocalYouTubeService localYouTubeService, 
            IOpenAIService openAIService,
            IHttpClientFactory httpClientFactory,
            IFacebookServiceFactory facebookMessageService
        )
        {
            _configuration = configuration;
            _logger = logger;
            _azureTableService = azureTableService;
            _localYouTubeService = localYouTubeService;
            _openAIService = openAIService;
            _httpClientFactory = httpClientFactory;
            _facebookServiceFactory = facebookMessageService;
        }

        public async Task<List<(Song Song, bool Success)>> PostNewSongToFacebookPage()
        {            
            _logger.LogInformation("Starting to post new songs to Facebook page...");

            var newSongs = await this.GetNewPlaylistSongs();
            var result = new List<(Song, bool)>();
            var playlistId = _configuration["YouTube:PlaylistId"];

            if (string.IsNullOrEmpty(playlistId))
            {
                throw new ArgumentNullException(nameof(playlistId), "PlaylistId cannot be null or empty.");
            }

            // check if there are any new songs
            if (newSongs == null || newSongs.Count == 0)
            {
                _logger.LogInformation("No new songs found.");

                return result;
            }

            // Check if there are any new songs, taking only the first song for posting to avoid spamming the Facebook page
            // this will be executed on scheduled time
            foreach (var song in newSongs.Take(1))
            {
                var response = await this._azureTableService.AddSongAsync(song);

                if (response)
                {
                    var songPostString = await this.GetElysianSongTake(song);
                    var postResponse = await this._facebookServiceFactory.Create(FacebookPostTypes.Link).Post(
                        new FacebookPost
                        {
                            Message = songPostString,
                            Link = $"https://music.youtube.com/watch?v={song.VideoId}&list={playlistId}",
                        });
                }

                result.Add((song, response));
            }

            _logger.LogInformation("Finished posting new songs to Facebook page.");

            return result;
        }

        public async Task PostNewMessageToFacebookPage(string message)
        {
            _logger.LogInformation("Starting to post new message to Facebook page...");

            if (!string.IsNullOrEmpty(message))
            {                
                var postResponse = await this._facebookServiceFactory.Create(FacebookPostTypes.Message).Post(
                    new FacebookPost
                    {
                        Message = message,
                    });
            }

            _logger.LogInformation("Finished posting new message to Facebook page.");
        }

        public async Task PostPhotoWithMessageToFacebookPage()
        {
            _logger.LogInformation("Starting to post new photo to Facebook page...");
            
            var message = string.Empty;
            var unsplashBuilder = new UnsplashBuilder(_configuration, _httpClientFactory.CreateClient());
            var unsplashModel = await unsplashBuilder
                                                .GetRandomImageUrl()
                                                .Query("music")
                                                .Orientation(UnsplashOrientationTypes.Landscape)
                                                .Count(1)
                                                .Build()
                                                .GetUnsplashPhoto();

            if (string.IsNullOrEmpty(unsplashModel.ImageUrl))
            {
                throw new ArgumentNullException(nameof(unsplashModel.ImageUrl), "Image URL cannot be null or empty.");
            }

            message = await this._openAIService.GetChatCompletion(@$"
                Image description: {unsplashModel.Description}
                The message should be about music and should be appealing to the audience. 
                The message should be in English and should not contain any links or hashtags. 
                The message should be no more than 300 characters long.
                Don't include any discription of the photo content.
            ");

            if (!string.IsNullOrEmpty(message))
            {
                var postResponse = await this._facebookServiceFactory.Create(FacebookPostTypes.Photo).Post(
                    new FacebookPost
                    {
                        Message = message,
                        ImageUrl = unsplashModel.ImageUrl
                    });
            }

            _logger.LogInformation("Finished posting new photo to Facebook page.");
        }

        private async Task<List<Song>> GetNewPlaylistSongs()
        {
            return await this._localYouTubeService.GetNewPlaylistSongsAsync();
        }

        private async Task<string> GetElysianSongTake(Song song)
        {
            if (song == null)
            {
                throw new ArgumentNullException(nameof(song));
            }

            if (string.IsNullOrEmpty(song.SongName))
            {
                throw new ArgumentException("Song name cannot be null or empty.", nameof(song.SongName));
            }

            if (string.IsNullOrEmpty(song.Artist))
            {
                throw new ArgumentException("Artist name cannot be null or empty.", nameof(song.Artist));
            }

            var response = await this._openAIService.GetSongChatCompletion(song);

            return response;
        }

        private async Task<List<Song>> GetTodaysSongs()
        {
            var newSongs = await this.GetNewPlaylistSongs();
            var todaysSongs = newSongs.Where(s => CommonHelper.isToday(s.PublishedAt)).ToList();

            return todaysSongs;
        }

        public async Task<string> GetTodaysSongsMessage()
        {
            var todaysSongs = await this.GetTodaysSongs();

            // check if there are any new songs
            if (todaysSongs == null || todaysSongs.Count == 0)
            {
                _logger.LogInformation("No songs added today.");

                return string.Empty;
            }

            var message = string.Empty;

            if (todaysSongs.Count > 0)
            {
                message += "Elysian Songs for today are:\n\n";
                message += string.Join("\n", todaysSongs.Select(s => $"{s.SongName} By {s.Artist}"));
                message += $"\n\nCheck out the full playlist here: https://bit.ly/ElysianWhispers";
                message = await this._openAIService.GetChatCompletion($"Make this message more appealing and add some emojis to it. {message}");
            }

            return message;

        }
    }
}
