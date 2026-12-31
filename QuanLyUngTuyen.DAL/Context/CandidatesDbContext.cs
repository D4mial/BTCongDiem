using Microsoft.EntityFrameworkCore;
using QuanLyUngTuyen.DAL.Connection;
using QuanLyUngTuyen.DAL.Entities;

namespace QuanLyUngTuyen.DAL.Context
{
    public class CandidatesDbContext : DbContext
    {
        public CandidatesDbContext()
        {
        }

        public CandidatesDbContext(DbContextOptions<CandidatesDbContext> options)
            : base(options)
        {
        }

        public DbSet<CandidateEntity> Candidates => Set<CandidateEntity>();
        public DbSet<SkillEntity> Skills => Set<SkillEntity>();
        public DbSet<CandidateSkillEntity> CandidateSkills => Set<CandidateSkillEntity>();
        public DbSet<JobEntity> Jobs => Set<JobEntity>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DatabaseHelper.GetConnectionString());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CandidateEntity>(entity =>
            {
                entity.ToTable("Candidate", "dbo");
                entity.HasKey(c => c.CVNo);
                entity.Property(c => c.CVNo).ValueGeneratedOnAdd();
                entity.Property(c => c.FullName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.EmailAddress).IsRequired().HasMaxLength(100);
                entity.HasIndex(c => c.EmailAddress).IsUnique();
                entity.Property(c => c.ExpectedSalary).HasColumnType("decimal(18, 2)");
            });

            modelBuilder.Entity<SkillEntity>(entity =>
            {
                entity.ToTable("Skill", "dbo");
                entity.HasKey(s => s.SkillNo);
                entity.Property(s => s.SkillNo).ValueGeneratedOnAdd();
                entity.Property(s => s.SkillName).IsRequired().HasMaxLength(100);
                entity.HasIndex(s => s.SkillName).IsUnique();
            });

            modelBuilder.Entity<CandidateSkillEntity>(entity =>
            {
                entity.ToTable("CandidateSkill", "dbo");
                entity.HasKey(cs => new { cs.CVNo, cs.SkillNo });

                entity.HasOne(cs => cs.Candidate)
                      .WithMany(c => c.CandidateSkills)
                      .HasForeignKey(cs => cs.CVNo)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cs => cs.Skill)
                      .WithMany(s => s.CandidateSkills)
                      .HasForeignKey(cs => cs.SkillNo)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<JobEntity>(entity =>
            {
                entity.ToTable("Job", "dbo");
                entity.HasKey(j => j.JobId);
                entity.Property(j => j.JobId).ValueGeneratedOnAdd();
                entity.Property(j => j.JobTitle).IsRequired().HasMaxLength(100);
                entity.Property(j => j.RequiredMaxSalary).HasColumnType("decimal(18, 2)");

                entity.HasOne(j => j.RequiredSkill)
                      .WithMany(s => s.Jobs)
                      .HasForeignKey(j => j.RequiredSkillId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
