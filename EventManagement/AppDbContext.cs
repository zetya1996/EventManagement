using EventManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventManagement
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {

        public DbSet<Event> Events { get; set; }
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            // AppUser - Event -- One-to-many
            builder.Entity<Event>().HasOne(e => e.Owner)
                .WithMany()
                .IsRequired();
        }
    }
}
