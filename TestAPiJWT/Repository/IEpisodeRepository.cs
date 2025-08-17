using TestAPiJWT.Models;

namespace TestAPiJWT.Repository
{
    public interface IEpisodeRepository : IRepository<Episode>
    {
        public  Task SaveChangesAsync();

    }
}
