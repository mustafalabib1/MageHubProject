using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;
using TestAPiJWT.Helpers;
using TestAPiJWT.Models;
using TestAPiJWT.Services;

namespace TestAPiJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController(IEventService eventService) : ControllerBase
    {
        // GET: api/Events
        [HttpGet]
        [Authorize(Roles =nameof(Roles.User))]
        public async Task<ActionResult<IEnumerable<Event>>> GetEvents()
        {
            var events = await eventService.GetAllEventsAsync();
            if (events == null || !events.Any())
            {
                return Ok("No events found.");
            }
            return Ok(events);
        }

        // GET: api/Events/5
        [HttpGet("{id}")]
        [Authorize(Roles =nameof(Roles.User))]
        public async Task<ActionResult<Event>> GetEvent(Guid id)
        {
            try
            {
                var eventEntity = await eventService.GetEventByIdAsync(id);
                return Ok(eventEntity);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/Events
        [HttpPost]
        [Authorize(Roles = nameof(Roles.Admin))]

        public async Task<ActionResult<Event>> PostEvent([FromBody] Event newEvent)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdEvent = await eventService.CreateEventAsync(newEvent);
            return CreatedAtAction(nameof(GetEvent), new { id = createdEvent.EventId }, createdEvent);
        }

        // PUT: api/Events/5
        [HttpPut("{id}")]
        [Authorize(Roles = nameof(Roles.Admin))]
        public async Task<IActionResult> PutEvent(Guid id, [FromBody] Event updatedEvent)
        {
            if (id != updatedEvent.EventId)
            {
                return BadRequest("ID in URL must match ID in body.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await eventService.UpdateEventAsync(updatedEvent);
                return NoContent(); // Standard success response for PUT
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Events/5
        [HttpDelete("{id}")]
        [Authorize(Roles = nameof(Roles.Admin))]

        public async Task<IActionResult> DeleteEvent(Guid id)
        {
            try
            {
                await eventService.DeleteEventAsync(id);
                return NoContent(); // Standard success response for DELETE
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}