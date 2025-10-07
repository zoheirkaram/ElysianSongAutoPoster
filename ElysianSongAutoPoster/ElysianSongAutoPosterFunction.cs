using ElysianSongAutoPoster.Services.Elysian;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace ElysianSongAutoPoster
{
    public class ElysianSongAutoPosterFunction
    {
        private readonly ILogger _logger;
        private readonly IElysianService _elysianService;

        public ElysianSongAutoPosterFunction(ILoggerFactory loggerFactory, IElysianService elysianService)
        {
            _logger = loggerFactory.CreateLogger<ElysianSongAutoPosterFunction>();
            _elysianService = elysianService;
        }

        // run the function every 24 hours
        [Function("ElysianSongAutoPoster")]
        public async Task Run([TimerTrigger("0 0 */24 * * *")] TimerInfo timer)
        {
            _logger.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");

            var result = await _elysianService.PostNewSongToFacebookPage();

            if (result?.Count > 0)
            {
                if (result.Where(r => !r.Success).Any())
                {
                    _logger.LogError("Songs Failed: ");

                    foreach (var (Song, Success) in result)
                    {
                        if (!Success)
                        {
                            _logger.LogError($"Song: {Song.SongName} - Artist: {Song.Artist}");
                        }
                    }
                }
                else
                {
                    _logger.LogInformation("Songs added successfully.");
                }
            }

            if (result?.Count == 0)
            {
                _logger.LogInformation("No new songs found.");
            }

            if (timer.ScheduleStatus is not null)
            {
                _logger.LogInformation($"Next timer schedule at: {timer.ScheduleStatus.Next}");
            }
        }

        // run the function every day at 23:00
        [Function("ElysianTodaysSongs")]
        public async Task GetTodaysSongs([TimerTrigger("0 0 23 * * *")] TimerInfo timer)
        {
            _logger.LogInformation("C# Timer trigger function processed a request.");

            var message = await _elysianService.GetTodaysSongsMessage();
            await _elysianService.PostNewMessageToFacebookPage(message);

            _logger.LogInformation("C#Timer trigger function processed a request.");

            if (timer.ScheduleStatus is not null)
            {
                _logger.LogInformation($"Next timer schedule at: {timer.ScheduleStatus.Next}");
            }
        }

        // run the function every 8 hours
        [Function("ElysianPhotoPoster")]
        public async Task PostElysianPhoto([TimerTrigger("0 0 */24 * * *")] TimerInfo timer)
        {
            _logger.LogInformation("C# Timer trigger function processed a request.");

            await _elysianService.PostPhotoWithMessageToFacebookPage();

            _logger.LogInformation("C# Timer trigger function processed a request.");

            if (timer.ScheduleStatus is not null)
            {
                _logger.LogInformation($"Next timer schedule at: {timer.ScheduleStatus.Next}");
            }

        }
    }
}
