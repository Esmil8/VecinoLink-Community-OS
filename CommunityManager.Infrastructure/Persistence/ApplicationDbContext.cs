using CommunityManager.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CommunityManager.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options){}

        public DbSet<Activity> Activities {get; set;}
        public DbSet<ActivityType> ActivityTypes {get; set;}
        public DbSet<Agreement> Agreements {get; set;}
        public DbSet<Attendance> Attendances {get; set;}
        public DbSet<Meeting> Meetings {get; set;}
        public DbSet<Member> Members {get; set;}
        public DbSet<MemberPhone> MemberPhones {get; set;}
        public DbSet<PhoneType> PhoneTypes {get; set;}
        public new DbSet<Role> Roles { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<WorkTask> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<WorkTask>()
                .Property(w => w.CostBudget)
                .HasPrecision(18, 2);
        }
        

        
        
    }
}

