using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TestAPiJWT.Data;
using TestAPiJWT.Models;

namespace TestAPiJWT.Repository
{
    public class EventRepository(ApplicationDbContext context) : IEventRepository
    {
        // CREATE operations
        public async Task AddAsync(Event entity)
        {
            await context.Events.AddAsync(entity);
            // Note: Saving is handled here. In a Unit of Work pattern, 
            // you might move SaveChangesAsync to a separate method.
        }

        public async Task AddRangeAsync(IEnumerable<Event> entities)
        {
            await context.Events.AddRangeAsync(entities);
        }

        // READ operations
        public async Task<Event?> GetByIdAsync(Guid id)
        {
            return await context.Events.FindAsync(id);
        }

        public async Task<IEnumerable<Event>> GetAllAsync()
        {
            return await context.Events.ToListAsync();
        }

        public async Task<IEnumerable<Event>> FindAsync(Expression<Func<Event, bool>> predicate)
        {
            return await context.Events.Where(predicate).ToListAsync();
        }

        // UPDATE operation
        public void Update(Event entity)
        {
            context.Events.Update(entity);
        }

        // DELETE operations
        public void Remove(Event entity)
        {
            context.Events.Remove(entity);
        }

        public void RemoveRange(IEnumerable<Event> entities)
        {
            context.Events.RemoveRange(entities);
        }
        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}