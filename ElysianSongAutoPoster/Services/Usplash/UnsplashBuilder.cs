using ElysianSongAutoPoster.Enums;
using ElysianSongAutoPoster.Helpers;
using ElysianSongAutoPoster.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text;
using static ElysianSongAutoPoster.Responses.UnsplashResponse;

namespace ElysianSongAutoPoster.Services.Usplash
{
    public class Unsplash : IUnsplash
    {
        public StringBuilder ImageUrlStringBuilder = new StringBuilder();
        public HttpClient _httpClient;

        public Unsplash(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<UnsplashModel> GetUnsplashPhoto()
        {
            var response = await _httpClient.GetAsync(ImageUrlStringBuilder.ToString());
            var responseString = await response.Content.ReadFromJsonAsync<UnsplashImage[]>();

            if (response.IsSuccessStatusCode)
            {
                if (responseString != null && responseString.Length > 0)
                {
                    return new UnsplashModel()
                    {
                        Description = responseString[0].Alt_description,
                        ImageUrl = responseString[0].Urls?.Regular ?? string.Empty
                    };
                }
                else
                {
                    throw new Exception("No image found.");
                }
            }
            else
            {
                throw new Exception($"Error: {response.StatusCode}");
            }
        }
    }


    public class UnsplashBuilder
    {
        private readonly string _clientId;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private Unsplash _unsplash;

        public UnsplashBuilder(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _clientId = _configuration["Unsplash:ClientId"] ?? string.Empty;
            _httpClient = httpClient;
            _unsplash = new Unsplash(_httpClient); // Moved initialization here to avoid CS0236
        }

        public UnsplashBuilder GetRandomImageUrl()
        {
            if (string.IsNullOrEmpty(_clientId))
            {
                throw new ArgumentNullException(nameof(_clientId), "ClientId cannot be null or empty.");
            }

            _unsplash.ImageUrlStringBuilder.Append($"https://api.unsplash.com/photos/random?client_id={_clientId}");

            return this;
        }

        public UnsplashBuilder Query(string query)
        {
            if (string.IsNullOrEmpty(query))
            {
                throw new ArgumentNullException(nameof(_clientId), "Query cannot be null or empty.");
            }

            _unsplash.ImageUrlStringBuilder.Append("&query=" + query);

            return this;
        }

        public UnsplashBuilder Orientation(UnsplashOrientationTypes orientation)
        {
            if (string.IsNullOrEmpty(orientation.GetDescription()))
            {
                throw new ArgumentNullException(nameof(_clientId), "Orientation cannot be null or empty.");
            }

            _unsplash.ImageUrlStringBuilder.Append("&orientation=" + orientation.GetDescription());

            return this;
        }

        public UnsplashBuilder Count(int count)
        {
            if (count <= 0)
            {
                throw new ArgumentNullException(nameof(_clientId), "Count cannot be zero or negative");
            }

            _unsplash.ImageUrlStringBuilder.Append("&count=" + count);

            return this;
        }

        public Unsplash Build()
        {
            if (string.IsNullOrEmpty(_unsplash.ImageUrlStringBuilder.ToString()))
            {
                throw new ArgumentNullException(nameof(_unsplash.ImageUrlStringBuilder), "Image Url String Builder cannot be null or empty.");
            }

            return _unsplash;
        }
    }

}
