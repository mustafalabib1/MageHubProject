using System.ComponentModel.DataAnnotations;

namespace TestAPiJWT.Models
{
    public class UserDetailsModel
    {
        [Required]
        public string Id { get; set; }
        [Required, MaxLength(100)]
        public string FirstName { get; set; }
        [Required, MaxLength(100)]
        public string LastName { get; set; }
        [Required]
        public DateOnly DateOfBirth { get; set; }
        [Required, MaxLength(50)]
        public string UserName { get; set; }
        [Required, MaxLength(128)]
        [EmailAddress]
        public string Email { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }
}
