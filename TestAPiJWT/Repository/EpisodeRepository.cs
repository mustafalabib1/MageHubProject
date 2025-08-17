using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TestAPiJWT.Data;
using TestAPiJWT.Models;

namespace TestAPiJWT.Repository
{
    public class EpisodeRepository(ApplicationDbContext context) : IEpisodeRepository
    {
        // CREATE operations
        public async Task AddAsync(Episode entity)
        {
            await context.Episodes.AddAsync(entity);
        }

        public async Task AddRangeAsync(IEnumerable<Episode> entities)
        {
            await context.Episodes.AddRangeAsync(entities);
        }

        // READ operations
        public async Task<Episode?> GetByIdAsync(Guid id)
        {
            // FindAsync is optimized for retrieving an entity by its primary key.
            return await context.Episodes.FindAsync(id);
        }

        public async Task<IEnumerable<Episode>> GetAllAsync()
        {
            return await context.Episodes.ToListAsync();
        }

        public async Task<IEnumerable<Episode>> FindAsync(Expression<Func<Episode, bool>> predicate)
        {
            return await context.Episodes.Where(predicate).ToListAsync();
        }

        // UPDATE operation
        public void Update(Episode entity)
        {
            // Marks the entity as Modified in the change tracker.
            context.Episodes.Update(entity);
        }

        // DELETE operations
        public void Remove(Episode entity)
        {
            // Marks the entity as Deleted in the change tracker.
            context.Episodes.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Episode> entities)
        {
            context.Episodes.RemoveRange(entities);
        }

        public async Task SaveChangesAsync()
        {
           await context.SaveChangesAsync();
        }
    }
}