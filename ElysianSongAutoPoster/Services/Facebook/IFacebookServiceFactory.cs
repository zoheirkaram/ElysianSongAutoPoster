using ElysianSongAutoPoster.Enums;

namespace ElysianSongAutoPoster.Services.Facebook
{
    public interface IFacebookServiceFactory
    {
        IFacebookService Create(FacebookPostTypes facebookPostTypes);
    }
}
