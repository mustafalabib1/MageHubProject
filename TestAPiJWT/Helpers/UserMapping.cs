using TestAPiJWT.Models;

namespace TestAPiJWT.Helpers
{
    public static class UserMapping
    {
        public static AppUser ToAppUser(this ResgisterModel model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            return new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
            };
        }
        public static ResgisterModel ToResgisterModel(this AppUser user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            return new ResgisterModel
            {
                UserName = user.UserName,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
            };
        }
        public static UserDetailsModel ToUserDetailsModel(this AppUser user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            return new UserDetailsModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                UserName = user.UserName,
                Email = user.Email,
                ProfilePictureUrl = user.ProfilePictureUrl,
                Roles = new List<string>() // This should be populated with actual roles if needed
            };
        }
        public static AppUser ToAppUser(this UserDetailsModel model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            return new AppUser
            {
                Id = model.Id,
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.UserName,
                Email = model.Email
            };
        }

        public static UserViewModel userViewModel(this AppUser user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            return new UserViewModel
            {
                Id = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                UserName = user.UserName,
                Email = user.Email
            };
        }

    }
}
