using System.ComponentModel.DataAnnotations;

namespace TestAPiJWT.Models
{
    public class Podcast
    {
        public Guid PodcastId { get; set; } = new Guid();
        [Required, MaxLength(100)]
        public string Tittle  { get; set; } = string.Empty;
        [Required, MaxLength(2500)]
        public string Description { get; set; } = string.Empty;
        [Required, MaxLength(350)]
        public String ImageUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<Episode> Episodes { get; set; } = new List<Episode>();
    }
}
