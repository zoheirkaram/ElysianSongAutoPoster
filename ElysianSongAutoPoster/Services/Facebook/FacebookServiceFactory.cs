using ElysianSongAutoPoster.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ElysianSongAutoPoster.Services.Facebook
{
    public sealed class FacebookServiceFactory : IFacebookServiceFactory
    {
        private readonly ILogger<IFacebookService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClient;

        public FacebookServiceFactory(
            ILogger<IFacebookService> logger,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory
            )
        {
            _logger = logger;
            _configuration = configuration;
            _httpClient = httpClientFactory;

        }

        public IFacebookService Create(FacebookPostTypes facebookPostTypes)
        {
            IFacebookService facebookService = facebookPostTypes switch
            {
                FacebookPostTypes.Message => new FacebookMessage(_httpClient, _configuration, _logger),
                FacebookPostTypes.Link => new FacebookLink(_httpClient, _configuration, _logger),
                FacebookPostTypes.Photo => new FacebookPhoto(_httpClient, _configuration, _logger),
                _ => throw new ArgumentOutOfRangeException(nameof(facebookPostTypes), facebookPostTypes, null),
            };

            return facebookService;
        }
    }
}
