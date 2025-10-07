using ElysianSongAutoPoster.Models;

namespace ElysianSongAutoPoster.Services.Usplash
{
    public interface IUnsplash
    {
        Task<UnsplashModel> GetUnsplashPhoto();
    }
}
