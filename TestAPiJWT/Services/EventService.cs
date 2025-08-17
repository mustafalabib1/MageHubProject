using TestAPiJWT.Models;
using TestAPiJWT.Repository;

namespace TestAPiJWT.Services
{
    public class EventService(IEventRepository eventRepository) : IEventService
    {
        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            return await eventRepository.GetAllAsync();
        }

        public async Task<Event?> GetEventByIdAsync(Guid id)
        {
            var eventEntity = await eventRepository.GetByIdAsync(id);
            if (eventEntity == null)
            {
                throw new KeyNotFoundException($"Event with ID {id} not found");
            }
            return eventEntity;
        }

        public async Task<Event> CreateEventAsync(Event newEvent)
        {
            if (newEvent == null)
            {
                throw new ArgumentNullException(nameof(newEvent));
            }
            await eventRepository.AddAsync(newEvent);
            await eventRepository.SaveChangesAsync(); // Save changes
            return newEvent;
        }

        public async Task UpdateEventAsync(Event updatedEvent)
        {
            if (updatedEvent == null)
            {
                throw new ArgumentNullException(nameof(updatedEvent));
            }

            var existingEvent = await eventRepository.GetByIdAsync(updatedEvent.EventId);
            if (existingEvent == null)
            {
                throw new KeyNotFoundException($"Event with ID {updatedEvent.EventId} not found");
            }

            existingEvent.Name = updatedEvent.Name;
            existingEvent.Description = updatedEvent.Description;
            existingEvent.StartDate = updatedEvent.StartDate;

            eventRepository.Update(existingEvent);
            await eventRepository.SaveChangesAsync(); // Save changes
        }

        public async Task DeleteEventAsync(Guid id)
        {
            var eventToDelete = await eventRepository.GetByIdAsync(id);
            if (eventToDelete == null)
            {
                throw new KeyNotFoundException($"Event with ID {id} not found");
            }
            eventRepository.Remove(eventToDelete);
            await eventRepository.SaveChangesAsync(); // Save changes
        }
    }
}
