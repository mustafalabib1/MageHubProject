using TestAPiJWT.Models;
using TestAPiJWT.Models.ViewModels;
using TestAPiJWT.Repository;

namespace TestAPiJWT.Services
{
    public class PodcastService(IPodcastRepository podcastRepository) : IPodcastService
    {
        public async Task<Podcast> CreatePodcastAsync(Podcast newPodcast)
        {
            if (newPodcast == null)
            {
                throw new ArgumentNullException(nameof(newPodcast), "New podcast cannot be null");
            }
            await podcastRepository.AddAsync(newPodcast);
            await podcastRepository.SaveChangesAsync(); // Save changes to the database
            return newPodcast;
        }

        public async Task DeletePodcastAsync(Guid id)
        {
            var podcast = await podcastRepository.GetByIdAsync(id);
            if (podcast == null)
            {
                throw new KeyNotFoundException($"Podcast with ID {id} not found");
            }
            podcastRepository.Remove(podcast);
            await podcastRepository.SaveChangesAsync(); // Save changes to the database

        }

        public async Task<IEnumerable<PodcastView>> GetAllPodcastsAsync()
        {
            return await podcastRepository.GetAllAsync()
                .ContinueWith(task => task.Result.Select(p => new PodcastView
                {
                    PodcastId = p.PodcastId,
                    ImageUrl = p.ImageUrl,
                    Tittle=p.Tittle,
                    Description=p.Description,
                    CreatedAt = p.CreatedAt
                }));
        }

        public async Task<Podcast?> GetPodcastByIdAsync(Guid id)
        {
            var podcast =await podcastRepository.GetByIdAsync(id);
            if (podcast == null)
            {
                throw new KeyNotFoundException($"Podcast with ID {id} not found");
            }
            return podcast;
        }

        public async Task UpdatePodcastAsync(Podcast updatedPodcast)
        {
            var existingPodcast =await podcastRepository.GetByIdAsync(updatedPodcast.PodcastId);
            if (updatedPodcast == null)
            {
                throw new ArgumentNullException(nameof(updatedPodcast), "Updated podcast cannot be null");
            }
            if (existingPodcast == null)
            {
                throw new KeyNotFoundException($"Podcast with ID {updatedPodcast.PodcastId} not found");
            }
            existingPodcast.ImageUrl = updatedPodcast.ImageUrl;
            existingPodcast.Tittle = updatedPodcast.Tittle;
            existingPodcast.Description = updatedPodcast.Description;
            existingPodcast.Episodes = updatedPodcast.Episodes;
            podcastRepository.Update(existingPodcast);
            await UpdatePodcastAsync(updatedPodcast);
            await podcastRepository.SaveChangesAsync(); // Save changes to the 
        }
    }
}
