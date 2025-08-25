using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TestAPiJWT.Helpers;
using TestAPiJWT.Models;

namespace TestAPiJWT.Services
{
    public class AuthService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IOptions<JwtOptions> jwtOptions) : IAuthService
    {
        public async Task<string> AddRoleAcyn(AddRoleModel model)
        {
            var user = await userManager.FindByIdAsync(model.UserId);
            if (user is null|| await roleManager.FindByNameAsync(model.RoleName) is null)
            {
                return "Invlaid UseId or role's Name";
            }
            else
            {
                var result = await userManager.AddToRoleAsync(user, model.RoleName);
                if (result.Succeeded)
                {
                    return "Role added successfully";
                }
                else
                {
                    return string.Join(" ", result.Errors.Select(e => e.Description));
                }
            }
        }
        public async Task<string> RemoveRoleAcyn(RemoveRoleModel model)
        {
            var user = await userManager.FindByIdAsync(model.UserId);
            if (user is null || await roleManager.FindByNameAsync(model.RoleName) is null)
            {
                return "Invlaid UseId or role's Name";
            }
            else
            {
                if(model.RoleName==nameof(Roles.User))
                    return "You cannot remove User role from a user";
                else if (model.RoleName == nameof(Roles.SupperAdmin))
                    return "You cannot remove Super Admin role from a user";
                else if (model.RoleName == nameof(Roles.Admin) && !await userManager.IsInRoleAsync(user, nameof(Roles.SupperAdmin)))
                    return "Super Admin user only who can remove Admin role ";
                else
                {
                    var result = await userManager.RemoveFromRoleAsync(user, model.RoleName);
                    if (result.Succeeded)
                    {
                        return "Role removed successfully";
                    }
                    else
                    {
                        return string.Join(" ", result.Errors.Select(e => e.Description));
                    }
                }
            }
        }
        public async Task<UserDetailsModel?> GetUser(string UserId)
        {
            var user = await userManager.FindByIdAsync(UserId);
            if (user is null)
                return null;
            var roles = await userManager.GetRolesAsync(user);
            var userDetails =user.ToUserDetailsModel();
            userDetails.Roles = roles.ToList();
            return userDetails;
        }
        public async Task<ICollection<UserViewModel>> GetAllUsersAsync()
        {
            var users = userManager.Users.Select(u => u.userViewModel()).ToList();
            return users;
        }

        public async Task<AuthModel> GetTokenAcyn(TokeRequstModel model)
        {
            var authModle = new AuthModel();
            authModle.IsAuthenticated = false;  
            var user =await userManager.FindByEmailAsync(model.Email);
            if (await userManager.CheckPasswordAsync(user,model.Password))
            {
                var jwtSecurityToken = await JwtSecurityToken(user);
                authModle.IsAuthenticated = true;
                authModle.Massage = "User authenticated successfully";
                authModle.Username = user.UserName;
                authModle.Email = user.Email;
                authModle.Roles = (await userManager.GetRolesAsync(user)).ToList();
                authModle.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
                authModle.Expiration = jwtSecurityToken.ValidTo;
            }
            else
            {
                authModle.Massage = "emial or passowrd is incorrect";
            }

            return authModle;

        }

        public async Task<AuthModel> RegisterAcyn(ResgisterModel model)
        {
            if(await userManager.FindByEmailAsync(model.Email) is not null)
            {
                return new AuthModel
                {
                    Massage = "Email already exists",
                    IsAuthenticated = false
                };
            }
            else if ( await userManager.FindByNameAsync(model.UserName) is not null)
            {
                return new AuthModel
                {
                    Massage = "Username already exists",
                    IsAuthenticated = false
                };
            }
            var user = model.ToAppUser();
            var result = await userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return new AuthModel
                {
                    Massage = string.Join(" ", errors),
                    IsAuthenticated = false
                };
            }
            await userManager.AddToRoleAsync(user, Roles.User.ToString());
            var jwtSecurityToken = await JwtSecurityToken(user);
            return new AuthModel
            {
                Massage = "User registered successfully",
                IsAuthenticated = true,
                Username = user.UserName,
                Email = user.Email,
                Roles = (await userManager.GetRolesAsync(user)).ToList(),
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                Expiration = jwtSecurityToken.ValidTo
            };
        }

        private async Task<JwtSecurityToken> JwtSecurityToken(AppUser user)
        {
            var roles = await userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id.ToString())
            };
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Value.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            return new JwtSecurityToken(
                issuer: jwtOptions.Value.Issuer,
                audience: jwtOptions.Value.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(jwtOptions.Value.ExpirationDays),
                signingCredentials: creds
            );
        }

        public async Task<UserDetailsModel> GetUserByNameAsync(string UserName)
        {
            var user= await userManager.FindByNameAsync(UserName);
            if (user is null)
                return null;
            var roles = await userManager.GetRolesAsync(user);
            var userDetails = user.ToUserDetailsModel();
            userDetails.Roles = roles.ToList();
            return userDetails;
        }

        public async Task<string> UpdateUser(Guid UserId, UserProfileUpdate model)
        {
            var user = await userManager.FindByIdAsync(UserId.ToString());
            if (user is null)
            {
                return "User not found";
            }
            if (model is null)
            {
                return "Invalid user update.";
            }
            user.Email = model.Email;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            if (!string.IsNullOrEmpty(model.ProfilePictureUrl))
            {
                user.ProfilePictureUrl = model.ProfilePictureUrl;
            }
            var result = await userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                return "User updated successfully.";
            }
            else
            {
                return string.Join(" ", result.Errors.Select(e => e.Description));
            }
        }

        public async Task<string> ChangePasswordAsync(ChangePasswordModel model)
        {
            var user = await userManager.FindByIdAsync(model.UserId);
            if (user is null)
            {
                return "User not found";
            }
            var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                return "Password changed successfully.";
            }
            else
            {
                return string.Join(" ", result.Errors.Select(e => e.Description));
            }
        }
    }
}
