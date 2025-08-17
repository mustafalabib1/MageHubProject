using System.ComponentModel.DataAnnotations;

namespace TestAPiJWT.Models
{
    public class Episode
    {
        public Guid EpisodeId { get; set; }=new Guid();
        [Required, MaxLength(100)]
        public string Tittle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string GuestName { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string HostName { get; set; } = string.Empty;
        public String ImageUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public Podcast Podcast { get; set; } = new Podcast();
    }
}
