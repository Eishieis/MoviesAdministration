using Microsoft.EntityFrameworkCore;
using MoviesAdministration.Models;

namespace MoviesAdministration.Data
{
    public class MovieDbContext : DbContext
    {
        public MovieDbContext(DbContextOptions<MovieDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public DbSet<AudienceRating> AudienceRatings { get; set; }

        public DbSet<MovieReview> MovieReviews { get; set; }

        public DbSet<UserSnapshot> UserSnapshots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.AudienceRating)
                .WithMany(a => a.Movies)
                .HasForeignKey(m => m.AudienceRatingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovieReview>()
                .HasOne(r => r.Movie)
                .WithMany(m => m.Reviews)
                .HasForeignKey(r => r.MovieId);

            modelBuilder.Entity<MovieReview>()
                .HasIndex(r => new { r.MovieId, r.CriticId })
                .IsUnique();
        }
    }
}