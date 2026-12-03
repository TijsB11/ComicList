using Microsoft.EntityFrameworkCore;
using Data_Access.Entities;

namespace Data_Access.Data
{
    public class ComicListContext : DbContext
    {
        public ComicListContext(
            DbContextOptions<ComicListContext> options)
            : base(options)
        {
        }

        public DbSet<DalUser> DalUsers { get; set; }
        public DbSet<SeriesRepo> DalSeries { get; set; }
        public DbSet<UserSeries> UserSeries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DalUser>(entity =>
            {
                entity.ToTable("users");

                entity.Property(u => u.UserId)
                    .HasColumnName("user_id");

                entity.Property(u => u.Username)
                    .HasColumnName("username");

                entity.Property(u => u.Password)
                    .HasColumnName("password_hash");

                entity.Property(u => u.Email)
                    .HasColumnName("email");
            });
           modelBuilder.Entity<SeriesRepo>(entity =>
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
           });

           modelBuilder.Entity<UserSeries>(entity =>
           {
               entity.ToTable("users_series");

               entity.Property(us => us.UserSeriesId)
                   .HasColumnName("user_series_id");

               entity.Property(us => us.UserId)
                   .HasColumnName("user_id");

               entity.Property(us => us.SeriesId)
                   .HasColumnName("series_id");

               entity.Property(us => us.LastReadAt)
                   .HasColumnName("last_read_at");

               entity.Property(us => us.ChaptersRead)
                   .HasColumnName("chapters_read");

               entity.Property(us => us.Website)
                   .HasColumnName("website");

               entity.Property(us => us.Notes)
                   .HasColumnName("notes");

               entity.Property(us => us.UserRating)
                   .HasColumnName("user_rating");
           });
        }
    }
}