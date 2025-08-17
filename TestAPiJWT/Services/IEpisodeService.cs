using TestAPiJWT.Models;

namespace TestAPiJWT.Services
{
    public interface IEpisodeService
    {
        Task<IEnumerable<Episode>> GetAllEpisodesAsync();
        Task<Episode?> GetEpisodeByIdAsync(Guid id);
        Task<Episode> CreateEpisodeAsync(Episode newEpisode);
        Task UpdateEpisodeAsync(Episode updatedEpisode);
        Task DeleteEpisodeAsync(Guid id);
    }
}
