using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TestAPiJWT.Data;
using TestAPiJWT.Models;

namespace TestAPiJWT.Repository
{
    public class PodcastRepository(ApplicationDbContext context) : IPodcastRepository
    {
        // CREATE operations
        public async Task AddAsync(Podcast entity)
        {
            await context.Podcasts.AddAsync(entity);
        }

        public async Task AddRangeAsync(IEnumerable<Podcast> entities)
        {
            await context.Podcasts.AddRangeAsync(entities);
        }

        // READ operations
        public async Task<Podcast?> GetByIdAsync(Guid id)
        {
            return await context.Podcasts.FindAsync(id);
        }

        public async Task<IEnumerable<Podcast>> GetAllAsync()
        {
            return await context.Podcasts.ToListAsync();
        }

        public async Task<IEnumerable<Podcast>> FindAsync(Expression<Func<Podcast, bool>> predicate)
        {
            return await context.Podcasts.Where(predicate).ToListAsync();
        }

        // UPDATE operation
        public void Update(Podcast entity)
        {
            context.Podcasts.Update(entity);
        }

        // DELETE operations
        public void Remove(Podcast entity)
        {
            context.Podcasts.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Podcast> entities)
        {
            context.Podcasts.RemoveRange(entities);
        }
        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}