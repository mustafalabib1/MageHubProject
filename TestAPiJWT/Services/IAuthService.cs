using TestAPiJWT.Models;

namespace TestAPiJWT.Services
{
    public interface IAuthService
    {
        Task<AuthModel> RegisterAcyn(ResgisterModel model);
        Task<AuthModel> GetTokenAcyn(TokeRequstModel model);
        Task<string> AddRoleAcyn(AddRoleModel model);
        Task<string> RemoveRoleAcyn(RemoveRoleModel model);
        Task<ICollection<UserViewModel>> GetAllUsersAsync();
        Task<UserDetailsModel> GetUser(string UserId);
        Task<UserDetailsModel> GetUserByNameAsync(string UserName);
        Task<string> UpdateUser(Guid UserId, UserProfileUpdate model);
        Task<string> ChangePasswordAsync(ChangePasswordModel model);
    }
}
