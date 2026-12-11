using Microsoft.EntityFrameworkCore;
using MoviesAdministration.Models;

namespace MoviesAdministration.Data
{
    // Manage database tables and relationships.
    public class MovieDbContext : DbContext
    {
        // Initialize database connection.
        public MovieDbContext(DbContextOptions<MovieDbContext> options)
            : base(options)
        {
        }

        // Database tables.
        public DbSet<Movie> Movies { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public DbSet<AudienceRating> AudienceRatings { get; set; }

        public DbSet<MovieReview> MovieReviews { get; set; }

        public DbSet<UserSnapshot> UserSnapshots { get; set; }

        // Configure table relationships.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Connect movies to genres.
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            // Connect movies to audience ratings.
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.AudienceRating)
                .WithMany(a => a.Movies)
                .HasForeignKey(m => m.AudienceRatingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Connect reviews to movies.
            modelBuilder.Entity<MovieReview>()
                .HasOne(r => r.Movie)
                .WithMany(m => m.Reviews)
                .HasForeignKey(r => r.MovieId);

            // Prevent duplicate reviews per critic and movie.
            modelBuilder.Entity<MovieReview>()
                .HasIndex(r => new { r.MovieId, r.CriticId })
                .IsUnique();
        }
    }
}