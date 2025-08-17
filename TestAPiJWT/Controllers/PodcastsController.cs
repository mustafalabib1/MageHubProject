using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestAPiJWT.Helpers;
using TestAPiJWT.Models;
using TestAPiJWT.Models.ViewModels;
using TestAPiJWT.Services;

namespace TestAPiJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PodcastsController(IPodcastService podcastService) : ControllerBase
    {
        // GET: api/Podcasts
        [HttpGet]
        [Authorize(Roles = nameof(Roles.User))]
        public async Task<ActionResult<IEnumerable<PodcastView>>> GetPodcasts()
        {
            var podcasts = await podcastService.GetAllPodcastsAsync();
            if (podcasts == null || !podcasts.Any())
            {
                return Ok("No podcasts found.");
            }
            return Ok(podcasts);
        }

        // GET: api/Podcasts/5
        [HttpGet("{id}")]
        [Authorize(Roles = nameof(Roles.User))]
        public async Task<ActionResult<Podcast>> GetPodcast(Guid id)
        {
            try
            {
                var podcast = await podcastService.GetPodcastByIdAsync(id);
                return Ok(podcast);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/Podcasts
        [HttpPost]
        [Authorize(Roles = nameof(Roles.Admin))]
        public async Task<ActionResult<Podcast>> PostPodcast([FromBody] Podcast newPodcast)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdPodcast = await podcastService.CreatePodcastAsync(newPodcast);
            return CreatedAtAction(nameof(GetPodcast), new { id = createdPodcast.PodcastId }, createdPodcast);
        }

        // PUT: api/Podcasts/5
        [HttpPut("{id}")]
        [Authorize(Roles = nameof(Roles.Admin))]
        public async Task<IActionResult> PutPodcast(Guid id, [FromBody] Podcast updatedPodcast)
        {
            if (id != updatedPodcast.PodcastId)
            {
                return BadRequest("ID in URL must match ID in body.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await podcastService.UpdatePodcastAsync(updatedPodcast);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Podcasts/5
        [HttpDelete("{id}")]
        [Authorize(Roles = nameof(Roles.Admin))]
        public async Task<IActionResult> DeletePodcast(Guid id)
        {
            try
            {
                await podcastService.DeletePodcastAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}