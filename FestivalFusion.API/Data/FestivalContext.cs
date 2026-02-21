// FestivalFusion.API/Data/FestivalContext.cs
using FestivalFusion.API.Modals.Domain;
using FestivalFusion.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace FestivalFusion.API.Data
{
    public class FestivalContext : DbContext
    {
        public FestivalContext(DbContextOptions<FestivalContext> options) : base(options)
        {
        }

        public DbSet<Festival> Festivals { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Sponsor> Sponsors { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Performance> Performances { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Performance Configuration
            modelBuilder.Entity<Performance>()
                .HasOne(p => p.Festival)
                .WithMany()
                .HasForeignKey(p => p.FestivalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Performance>()
                .HasOne(p => p.Artist)
                .WithMany()
                .HasForeignKey(p => p.ArtistId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Performance>()
                .Property(p => p.TicketPrice)
                .HasPrecision(18, 2);

            // Booking Configuration
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Performance)
                .WithMany()
                .HasForeignKey(b => b.PerformanceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Festival)
                .WithMany()
                .HasForeignKey(b => b.FestivalId)
                .OnDelete(DeleteBehavior.Restrict);

            // REMOVED: User relationship - it's in a different database
            // modelBuilder.Entity<Booking>()
            //     .HasOne(b => b.User)
            //     .WithMany()
            //     .HasForeignKey(b => b.UserId)
            //     .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalPrice)
                .HasPrecision(18, 2);

            // Ticket Configuration
            modelBuilder.Entity<Ticket>()
                .Property(t => t.Price)
                .HasPrecision(18, 2);
        }
    }
}