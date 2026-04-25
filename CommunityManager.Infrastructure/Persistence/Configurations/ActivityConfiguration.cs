using CommunityManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommunityManager.Infrastructure.Persistence.Configurations
{
    public class ActivityConfiguration : IEntityTypeConfiguration<Activity>
    {
        public void Configure(EntityTypeBuilder<Activity> builder)
        {
            builder.HasKey(x => x.ActivityId);
            builder.Property( x => x.Title).IsRequired().HasMaxLength(100);
            builder.Property( x => x.Description).IsRequired().HasMaxLength(1000);
            builder.Property( x => x.ScheduledDate).IsRequired();
            builder.Property( x => x.ActivityTypeId).IsRequired();

            builder.HasOne(x => x.ActivityType).WithMany(x => x.Activities).HasForeignKey(x => x.ActivityTypeId);
        }
    }
}
