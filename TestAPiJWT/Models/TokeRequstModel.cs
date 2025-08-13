using System.ComponentModel.DataAnnotations;

namespace TestAPiJWT.Models
{
    public class TokeRequstModel
    {
        [Required,MaxLength(128)]
        [EmailAddress]
        public string Email { get; set; }
        [Required, MinLength(8), MaxLength(50)]

        public string Password { get; set; }
    }
}
