using MoviesApp.Models;

using Microsoft.EntityFrameworkCore;

namespace MoviesApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {}

        public DbSet<User> Users => Set<User>();
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Rating> Ratings => Set<Rating>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Unique username
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            //Rating belongs to a user
            modelBuilder.Entity<Rating>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.UserId);

            //Rating belongs to a movie
            modelBuilder.Entity<Rating>()
                .HasOne<Movie>()
                .WithMany()
                .HasForeignKey(r => r.MovieId);
        }
    }
}
