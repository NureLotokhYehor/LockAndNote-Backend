using LockAndNote.Backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LockAndNote.Backend.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserCredential> UserCredentials { get; set; }
        public DbSet<UserNote> UserNotes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Конфигурация таблицы UserNotes
            builder.Entity<UserNote>(entity =>
            {
                entity.ToTable("UserNotes");
                
                entity.HasKey(e => e.NoteId);

                entity.Property(e => e.Title)
                      .HasMaxLength(256)
                      .IsRequired();

                entity.Property(e => e.Content)
                      .IsRequired();

                // Настройка дефолтного значения времени на стороне SQL Server
                entity.Property(e => e.CreationDate)
                      .HasDefaultValueSql("GETUTCDATE()")
                      .IsRequired();

                entity.Property(e => e.IsLocked)
                      .HasDefaultValue(false)
                      .IsRequired();

                // Каскадное удаление заметок при удалении пользователя
                entity.HasOne(d => d.User)
                      .WithMany(p => p.Notes)
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Конфигурация таблицы UserCredentials
            builder.Entity<UserCredential>(entity =>
            {
                entity.ToTable("UserCredentials");

                entity.HasKey(e => e.CredentialId);

                entity.Property(e => e.EncryptedUsername)
                      .HasMaxLength(256)
                      .IsRequired();

                entity.Property(e => e.EncryptedPassword)
                      .HasMaxLength(256)
                      .IsRequired();

                // Каскадное удаление аккаунтов при удалении пользователя
                entity.HasOne(d => d.User)
                      .WithMany(p => p.Credentials)
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}