using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestAPiJWT.Helpers;
using TestAPiJWT.Models;
using TestAPiJWT.Services;

namespace TestAPiJWT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] ResgisterModel model)
        {
            if (model is null)
            {
                return BadRequest("Invalid registration model.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await authService.RegisterAcyn(model);
            if (result.IsAuthenticated)
            {
                return Ok(result);
            }
            return BadRequest(result.Massage);
        }
        [HttpPost("Login")]
        public async Task<IActionResult> LoginAsync([FromBody] TokeRequstModel model)
        {
            if (model is null)
            {
                return BadRequest("Invalid login model.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await authService.GetTokenAcyn(model);
            if (result.IsAuthenticated)
            {
                return Ok(result);
            }
            return Unauthorized(result.Massage);
        }
        [Authorize(Roles = nameof(Roles.Admin))]
        [HttpPost("AddRole")]
        public async Task<IActionResult> AddRoleAsync([FromBody] AddRoleModel model)
        {
            if (model is null)
            {
                return BadRequest("Invalid role model.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await authService.AddRoleAcyn(model);
            if (result == "Role added successfully")
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [Authorize(Roles = nameof(Roles.Admin))]
        [HttpPost("RemoveRole")]
        public async Task<IActionResult> RemoveRoleAsync([FromBody] RemoveRoleModel model)
        {
            if (model is null)
            {
                return BadRequest("Invalid role model.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await authService.RemoveRoleAcyn(model);
            if (result == "Role removed successfully")
            {
                return Ok(result);
            }
            return BadRequest(result);
        }


        [Authorize(Roles = nameof(Roles.Admin))]
        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUserAsync(string UserId)
        {
            var user = await authService.GetUser(UserId);
            return user is not null ? Ok(user) : NotFound("User not found.");
        }
        [Authorize(Roles = nameof(Roles.Admin))]
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            var users = await authService.GetAllUsersAsync();
            if (users is null || !users.Any())
            {
                return Ok("No users found.");
            }
            return Ok(users);
        }
    }
}
