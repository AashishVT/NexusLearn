using Microsoft.EntityFrameworkCore;
using SkillForge.Domain.Entities;

namespace SkillForge.Infrastructure.Data.Contexts
{
    public class SkillForgeDbContext : DbContext
    {
        public SkillForgeDbContext(DbContextOptions<SkillForgeDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<UserSkill> UserSkills { get; set; }
        public DbSet<LearningPath> LearningPaths { get; set; }
        public DbSet<LearningPathStep> LearningPathSteps { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<AssessmentQuestion> AssessmentQuestions { get; set; }
        public DbSet<UserAssessmentResult> UserAssessmentResults { get; set; }
        public DbSet<CognitiveProfile> CognitiveProfiles { get; set; }
        public DbSet<LearningResource> LearningResources { get; set; }
        public DbSet<ResourceSkillMapping> ResourceSkillMappings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>()
                .HasKey(u => u.UserId);
            modelBuilder.Entity<User>()
                .HasMany(u => u.RefreshTokens)
                .WithOne(rt => rt.User);

            // Skills configuration
            modelBuilder.Entity<Skill>()
                .HasKey(s => s.SkillId);
            modelBuilder.Entity<Skill>()
                .HasMany(s => s.ChildSkills)
                .WithOne(s => s.ParentSkill)
                .HasForeignKey(s => s.ParentSkillId);

            // UserSkill configuration
            modelBuilder.Entity<UserSkill>()
                .HasKey(us => us.UserSkillId);
            modelBuilder.Entity<UserSkill>()
                .HasIndex(us => new { us.UserId, us.SkillId })
                .IsUnique();

            // Learning Path configuration
            modelBuilder.Entity<LearningPath>()
                .HasKey(lp => lp.PathId);
            modelBuilder.Entity<LearningPath>()
                .HasMany(lp => lp.Steps)
                .WithOne(lps => lps.LearningPath);

            // Assessment configuration
            modelBuilder.Entity<Assessment>()
                .HasKey(a => a.AssessmentId);
            modelBuilder.Entity<Assessment>()
                .HasMany(a => a.Questions)
                .WithOne(aq => aq.Assessment);
            modelBuilder.Entity<Assessment>()
                .HasMany(a => a.Results)
                .WithOne(uar => uar.Assessment);

            // CognitiveProfile configuration
            modelBuilder.Entity<CognitiveProfile>()
                .HasKey(cp => cp.ProfileId);
            modelBuilder.Entity<CognitiveProfile>()
                .HasOne(cp => cp.User)
                .WithMany()
                .HasForeignKey(cp => cp.UserId);

            // LearningResource configuration
            modelBuilder.Entity<LearningResource>()
                .HasKey(lr => lr.ResourceId);

            // ResourceSkillMapping configuration
            modelBuilder.Entity<ResourceSkillMapping>()
                .HasKey(rsm => rsm.MappingId);
        }
    }
}