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
        public string ProfilePictureUrl { get; set; } = string.Empty;
        public List<Event> eventAttending { get; set; } = new List<Event>();
        public List<Event>? eventCreated { get; set; } = new List<Event>();
    }
}
