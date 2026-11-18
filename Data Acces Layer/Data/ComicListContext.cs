using Microsoft.EntityFrameworkCore;
using Data_Access.Models;

namespace Data_Access.Data
{
    public class ComicListContext : DbContext
    {
        public ComicListContext(
            DbContextOptions<ComicListContext> options)
            : base(options)
        {
        }

        public DbSet<UserDal> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserDal>(entity =>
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
        }
    }
}