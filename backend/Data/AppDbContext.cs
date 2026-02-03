using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Translation> Translations { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Analysis> Analyses { get; set; }
        public DbSet<Translator> Translators { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Translator>().HasData(
                new Translator { Id = 1, Name = "ChatGpt" },
                new Translator { Id = 2, Name = "Google Translate" },
                new Translator { Id = 3, Name = "DeepL" },
                new Translator { Id = 4, Name = "Microsoft Translator" }
            );

            modelBuilder.Entity<User>()
                .HasMany(u => u.Translations)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<Translator>()
                .HasMany(t => t.Feedbacks)
                .WithOne(f => f.Translator)
                .HasForeignKey(f => f.TranslatorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}