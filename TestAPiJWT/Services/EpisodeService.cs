using TestAPiJWT.Models;
using TestAPiJWT.Repository;

namespace TestAPiJWT.Services
{
    public class EpisodeService(IEpisodeRepository episodeRepository) : IEpisodeService
    {
        public async Task<IEnumerable<Episode>> GetAllEpisodesAsync()
        {
            return await episodeRepository.GetAllAsync();
        }



        public async Task<Episode?> GetEpisodeByIdAsync(Guid id)
        {
            var episode = await episodeRepository.GetByIdAsync(id);
            if (episode == null)
            {
                throw new KeyNotFoundException($"Episode with ID {id} not found");
            }
            return episode;
        }

        public async Task<Episode> CreateEpisodeAsync(Episode newEpisode)
        {
            if (newEpisode == null)
            {
                throw new ArgumentNullException(nameof(newEpisode));
            }
            await episodeRepository.AddAsync(newEpisode);
            await episodeRepository.SaveChangesAsync(); // Save changes
            return newEpisode;
        }

        public async Task UpdateEpisodeAsync(Episode updatedEpisode)
        {
            if (updatedEpisode == null)
            {
                throw new ArgumentNullException(nameof(updatedEpisode));
            }

            var existingEpisode = await episodeRepository.GetByIdAsync(updatedEpisode.EpisodeId);
            if (existingEpisode == null)
            {
                throw new KeyNotFoundException($"Episode with ID {updatedEpisode.EpisodeId} not found");
            }

            existingEpisode.Tittle = updatedEpisode.Tittle;
            existingEpisode.Description = updatedEpisode.Description;
            existingEpisode.HostName = updatedEpisode.HostName;
            existingEpisode.GuestName = updatedEpisode.GuestName;


            episodeRepository.Update(existingEpisode);
            await episodeRepository.SaveChangesAsync(); // Save changes
        }

        public async Task DeleteEpisodeAsync(Guid id)
        {
            var episodeToDelete = await episodeRepository.GetByIdAsync(id);
            if (episodeToDelete == null)
            {
                throw new KeyNotFoundException($"Episode with ID {id} not found");
            }
            episodeRepository.Remove(episodeToDelete);
            await episodeRepository.SaveChangesAsync(); // Save changes
        }
    }
}