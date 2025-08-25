using System.ComponentModel.DataAnnotations;

namespace TestAPiJWT.Models
{
    public class UserProfileUpdate
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; }
        [Required, MaxLength(100)]
        public string LastName { get; set; }
        [Required, MaxLength(50)]

        [EmailAddress]
        public string Email { get; set; }
        public string ProfilePictureUrl { get; set; } = string.Empty;

    }
}
