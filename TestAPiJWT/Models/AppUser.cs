using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TestAPiJWT.Models
{
    public class AppUser : IdentityUser 
    {
        [Required,MaxLength(50)]
        public string FirstName { get; set; }
        [Required,MaxLength(50)]
        public string LastName { get; set; }
        [Required]
        public DateOnly DateOfBirth { get; set; }
    }
}
