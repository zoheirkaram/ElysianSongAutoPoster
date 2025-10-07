using ElysianSongAutoPoster.Entities;
using ElysianSongAutoPoster.Models;

namespace ElysianSongAutoPoster.Services.Facebook
{
    public interface IFacebookService
    {
        Task<bool> Post(FacebookPost facebookPost);
    }
}
