using System.ComponentModel.DataAnnotations;

namespace TestAPiJWT.Models.ViewModels
{
    public class PodcastView
    {
        public Guid PodcastId { get; set; }
        public string Tittle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public String ImageUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
