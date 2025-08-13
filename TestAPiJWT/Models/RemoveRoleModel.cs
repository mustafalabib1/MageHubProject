using System.ComponentModel.DataAnnotations;

namespace TestAPiJWT.Models
{
    public class RemoveRoleModel
    {
        [Required]
        public string UserId { get; set; }
        [Required]
        public string RoleName { get; set; }
    }
}
