using TestAPiJWT.Models;

namespace TestAPiJWT.Repository
{
    public interface IEventRepository : IRepository<Event>
    {
        public Task SaveChangesAsync();
    }
}
