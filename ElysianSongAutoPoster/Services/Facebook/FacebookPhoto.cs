using ElysianSongAutoPoster.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ElysianSongAutoPoster.Services.Facebook
{
    public class FacebookPhoto : IFacebookService
    {

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<IFacebookService> _logger;

        public FacebookPhoto(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<IFacebookService> logger
        )
        {
            _httpClient = httpClientFactory.CreateClient();
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> Post(FacebookPost facebookPost)
        {
            _logger.LogInformation("Post to Facebook started");

            if (string.IsNullOrEmpty(facebookPost.Message))
            {
                _logger.LogError("Message cannot be null or empty.");

                throw new ArgumentNullException(nameof(facebookPost.Message), "Message cannot be null or empty.");
            }

            var pageId = _configuration["Facebook:PageId"];
            var FacebookAccessToken = _configuration["FacebooK:PageAccessToken"];
            var playlistId = _configuration["YouTube:PlaylistId"];

            if (string.IsNullOrEmpty(pageId))
            {
                throw new ArgumentNullException(nameof(pageId), "PageId cannot be null or empty.");
            }

            if (string.IsNullOrEmpty(FacebookAccessToken))
            {
                throw new ArgumentNullException(nameof(FacebookAccessToken), "FacebookAccessToken cannot be null or empty.");
            }

            if (string.IsNullOrEmpty(playlistId))
            {
                throw new ArgumentNullException(nameof(playlistId), "PlaylistId cannot be null or empty.");
            }

            if (string.IsNullOrEmpty(facebookPost.ImageUrl))
            {
                throw new ArgumentNullException(nameof(facebookPost.ImageUrl), "ImageUrl cannot be null or empty.");
            }

            var url = $"https://graph.facebook.com/{pageId}/photos";
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("message", facebookPost.Message),
                new KeyValuePair<string, string>("url", facebookPost.ImageUrl),
                new KeyValuePair<string, string>("access_token", FacebookAccessToken)
            });

            var response = await _httpClient.PostAsync(url, content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation($"Successfully posted to Facebook: {response.StatusCode} - {responseString}");

                return true;
            }
            else
            {
                _logger.LogError($"Failed to post to Facebook: {response.StatusCode} - {responseString}");

                throw new Exception($"Failed to post to Facebook: {response.StatusCode} - {responseString}");
            }
        }
    }
}
