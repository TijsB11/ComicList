using Microsoft.EntityFrameworkCore;
using ComicList.Models;

namespace ComicList.Data
{
    public class ComicListContext : DbContext
    {
        public ComicListContext(DbContextOptions<ComicListContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Series> Series { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.Property(u => u.UserId)
                    .HasColumnName("user_id");

                entity.Property(u => u.UserName)
                    .HasColumnName("user_name");

                entity.Property(u => u.PasswordHash)
                    .HasColumnName("password_hash");

                entity.Property(u => u.Email)
                    .HasColumnName("email");
            });

            modelBuilder.Entity<Series>(entity =>
            {
                entity.ToTable("series");

                entity.Property(s => s.SeriesId)
                    .HasColumnName("series_id");

                entity.Property(s => s.Title)
                    .HasColumnName("title");

                entity.Property(s => s.Description)
                    .HasColumnName("description");

                entity.Property(s => s.Genre)
                    .HasColumnName("genre");

                entity.Property(s => s.Rating)
                    .HasColumnName("rating");

                entity.Property(s => s.Cover)
                    .HasColumnName("cover");

                entity.Property(s => s.PublishDate)
                    .HasColumnName("publish_date");
            });
        }
    }
}