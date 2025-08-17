namespace TestAPiJWT.Models
{
    public class Event
    {
        public Guid EventId { get; set; }= new Guid();
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsPublic { get; set; } = true;
        public AppUser CreatedBy { get; set; }
        public List<AppUser> Attendees { get; set; } = new List<AppUser>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
