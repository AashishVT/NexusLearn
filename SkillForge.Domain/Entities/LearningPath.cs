using System;
using System.Collections.Generic;

namespace SkillForge.Domain.Entities
{
    public class LearningPath
    {
        public Guid PathId { get; set; }
        public Guid UserId { get; set; }
        public required string PathName { get; set; }
        public Guid? TargetGoalId { get; set; } // Link to career goal
        public int EstimatedDurationDays { get; set; }
        public string? DifficultyLevel { get; set; }
        public bool IsAIGenerated { get; set; } = true;
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastUpdatedAt { get; set; }
        public decimal CompletionPercentage { get; set; }
        public string Status { get; set; } = "Active"; // Active, Paused, Completed, Abandoned
        public string? Description { get; set; }

        // Navigation properties
        public virtual User? User { get; set; }
        public virtual ICollection<LearningPathStep> Steps { get; set; } = new List<LearningPathStep>();

        public static LearningPath Create(Guid userId, string pathName, int estimatedDays, string? difficultyLevel = null)
        {
            return new LearningPath
            {
                PathId = Guid.NewGuid(),
                UserId = userId,
                PathName = pathName,
                EstimatedDurationDays = estimatedDays,
                DifficultyLevel = difficultyLevel,
                GeneratedAt = DateTime.UtcNow,
                Status = "Active"
            };
        }
    }

    public class LearningPathStep
    {
        public Guid StepId { get; set; }
        public Guid PathId { get; set; }
        public Guid SkillId { get; set; }
        public int StepOrder { get; set; }
        public decimal EstimatedHours { get; set; }
        public bool IsMandatory { get; set; } = true;
        public string? Prerequisites { get; set; } // JSON array of StepIds
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Resources { get; set; } // JSONB: flexible for various resource types
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual LearningPath? LearningPath { get; set; }
        public virtual Skill? Skill { get; set; }

        public static LearningPathStep Create(Guid pathId, Guid skillId, int order, decimal estimatedHours)
        {
            return new LearningPathStep
            {
                StepId = Guid.NewGuid(),
                PathId = pathId,
                SkillId = skillId,
                StepOrder = order,
                EstimatedHours = estimatedHours,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
