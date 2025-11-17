using System;
using System.Collections.Generic;

namespace SkillForge.Domain.Entities
{
    public class Skill
    {
        public Guid SkillId { get; set; }
        public required string SkillName { get; set; }
        public string? Category { get; set; }
        public int DifficultyLevel { get; set; } // 1-10
        public int AverageTimeToProficiencyHours { get; set; }
        public string? Description { get; set; }
        public string? Tags { get; set; } // comma-separated or JSON
        public Guid? ParentSkillId { get; set; } // For skill hierarchies
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual Skill? ParentSkill { get; set; }
        public virtual ICollection<Skill> ChildSkills { get; set; } = new List<Skill>();
        public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
        public virtual ICollection<ResourceSkillMapping> ResourceMappings { get; set; } = new List<ResourceSkillMapping>();

        public static Skill Create(string skillName, string? category, int difficultyLevel, int proficiencyHours, string? description = null)
        {
            return new Skill
            {
                SkillId = Guid.NewGuid(),
                SkillName = skillName,
                Category = category,
                DifficultyLevel = difficultyLevel,
                AverageTimeToProficiencyHours = proficiencyHours,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };
        }
    }

    public class UserSkill
    {
        public Guid UserSkillId { get; set; }
        public Guid UserId { get; set; }
        public Guid SkillId { get; set; }
        public decimal CurrentProficiencyLevel { get; set; } // 0-100
        public DateTime? AssessedAt { get; set; }
        public DateTime? LastPracticedAt { get; set; }
        public decimal TimeInvestedHours { get; set; }
        public decimal ConfidenceScore { get; set; } // 0-100
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual User? User { get; set; }
        public virtual Skill? Skill { get; set; }

        public static UserSkill Create(Guid userId, Guid skillId, decimal proficiencyLevel, decimal confidenceScore)
        {
            return new UserSkill
            {
                UserSkillId = Guid.NewGuid(),
                UserId = userId,
                SkillId = skillId,
                CurrentProficiencyLevel = proficiencyLevel,
                ConfidenceScore = confidenceScore,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
