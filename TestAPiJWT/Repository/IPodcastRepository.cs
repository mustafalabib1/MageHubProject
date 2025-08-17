using TestAPiJWT.Models;

namespace TestAPiJWT.Repository
{
    public interface IPodcastRepository : IRepository<Podcast>
    {
        public Task SaveChangesAsync();

    }
}
