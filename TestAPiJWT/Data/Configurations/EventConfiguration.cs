using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAPiJWT.Models;

namespace TestAPiJWT.Data.Configurations
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasKey(e => e.EventId);
            builder.HasMany(e => e.Attendees).WithMany(u => u.eventAttending);
            builder.HasOne(e => e.CreatedBy).WithMany(u => u.eventCreated).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
