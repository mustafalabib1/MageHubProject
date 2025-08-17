using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestAPiJWT.Helpers;
using TestAPiJWT.Models;
using TestAPiJWT.Services;

namespace TestAPiJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EpisodesController(IEpisodeService episodeService) : ControllerBase
    {
        // GET: api/Episodes
        [HttpGet]
        [Authorize(Roles = nameof(Roles.User))]
        public async Task<ActionResult<IEnumerable<Episode>>> GetEpisodes()
        {
            var episodes = await episodeService.GetAllEpisodesAsync();
            if (episodes == null || !episodes.Any())
            {
                return Ok("No episodes found.");
            }
            return Ok(episodes);
        }

        // GET: api/Episodes/5
        [HttpGet("{id}")]
        [Authorize(Roles = nameof(Roles.User))]
        public async Task<ActionResult<Episode>> GetEpisode(Guid id)
        {
            try
            {
                var episode = await episodeService.GetEpisodeByIdAsync(id);
                return Ok(episode);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/Episodes
        [HttpPost]
        [Authorize(Roles = nameof(Roles.Admin))]
        public async Task<ActionResult<Episode>> PostEpisode([FromBody] Episode newEpisode)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdEpisode = await episodeService.CreateEpisodeAsync(newEpisode);
            return CreatedAtAction(nameof(GetEpisode), new { id = createdEpisode.EpisodeId }, createdEpisode);
        }

        // PUT: api/Episodes/5
        [HttpPut("{id}")]
        [Authorize(Roles = nameof(Roles.Admin))]
        public async Task<IActionResult> PutEpisode(Guid id, [FromBody] Episode updatedEpisode)
        {
            if (id != updatedEpisode.EpisodeId)
            {
                return BadRequest("ID in URL must match ID in body.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await episodeService.UpdateEpisodeAsync(updatedEpisode);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Episodes/5
        [HttpDelete("{id}")]
        [Authorize(Roles = nameof(Roles.Admin))]
        public async Task<IActionResult> DeleteEpisode(Guid id)
        {
            try
            {
                await episodeService.DeleteEpisodeAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}