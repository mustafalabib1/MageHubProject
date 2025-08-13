using System.ComponentModel.DataAnnotations;

namespace TestAPiJWT.Models
{
    public class ResgisterModel
    {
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
        [Required, MinLength(8), MaxLength(50)]
        public string Password { get; set; }
    }
}
