using Microsoft.EntityFrameworkCore;
using Job_Description_Optimization.Models;

namespace Job_Description_Optimization.Models.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<JobDescription> JobDescriptions { get; set; }
        public DbSet<AnalysisResult> AnalysisResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();

                entity.HasMany(e => e.JobDescriptions)
                    .WithOne(e => e.User)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // JobDescription Configuration
            modelBuilder.Entity<JobDescription>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasMany(e => e.AnalysisResults)
                    .WithOne(e => e.JobDescription)
                    .HasForeignKey(e => e.JobDescriptionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // AnalysisResult Configuration
            modelBuilder.Entity<AnalysisResult>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}