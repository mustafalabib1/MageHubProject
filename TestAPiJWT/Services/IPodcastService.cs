using TestAPiJWT.Models;
using TestAPiJWT.Models.ViewModels;

namespace TestAPiJWT.Services
{
    public interface IPodcastService
    {
        Task<IEnumerable<PodcastView>> GetAllPodcastsAsync();
        Task<Podcast?> GetPodcastByIdAsync(Guid id);
        Task<Podcast> CreatePodcastAsync(Podcast newPodcast);
        Task UpdatePodcastAsync(Podcast updatedPodcast);
        Task DeletePodcastAsync(Guid id);
    }
}
