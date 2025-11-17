using System;
using System.Collections.Generic;

namespace SkillForge.Domain.Entities
{
    public class Assessment
    {
        public Guid AssessmentId { get; set; }
        public Guid SkillId { get; set; }
        public required string AssessmentName { get; set; }
        public string? Description { get; set; }
        public string? DifficultyLevel { get; set; }
        public int EstimatedDurationMinutes { get; set; }
        public decimal PassingScore { get; set; } // 0-100
        public bool IsActive { get; set; } = true;
        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Skill? Skill { get; set; }
        public virtual User? Creator { get; set; }
        public virtual ICollection<AssessmentQuestion> Questions { get; set; } = new List<AssessmentQuestion>();
        public virtual ICollection<UserAssessmentResult> Results { get; set; } = new List<UserAssessmentResult>();

        public static Assessment Create(Guid skillId, string name, Guid createdBy, string? description = null)
        {
            return new Assessment
            {
                AssessmentId = Guid.NewGuid(),
                SkillId = skillId,
                AssessmentName = name,
                Description = description,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
        }
    }

    public class AssessmentQuestion
    {
        public Guid QuestionId { get; set; }
        public Guid AssessmentId { get; set; }
        public required string QuestionText { get; set; }
        public string QuestionType { get; set; } = "MultipleChoice"; // MultipleChoice, TrueFalse, Coding, Essay
        public string? Options { get; set; } // JSON
        public string? CorrectAnswer { get; set; }
        public int Points { get; set; }
        public string? Explanation { get; set; }
        public int OrderIndex { get; set; }

        // Navigation properties
        public virtual Assessment? Assessment { get; set; }

        public static AssessmentQuestion Create(Guid assessmentId, string questionText, string questionType, int points, int orderIndex)
        {
            return new AssessmentQuestion
            {
                QuestionId = Guid.NewGuid(),
                AssessmentId = assessmentId,
                QuestionText = questionText,
                QuestionType = questionType,
                Points = points,
                OrderIndex = orderIndex
            };
        }
    }

    public class UserAssessmentResult
    {
        public Guid ResultId { get; set; }
        public Guid UserId { get; set; }
        public Guid AssessmentId { get; set; }
        public decimal Score { get; set; }
        public decimal MaxScore { get; set; }
        public decimal Percentage { get; set; }
        public int TimeTakenMinutes { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime CompletedAt { get; set; }
        public string? Answers { get; set; } // JSON
        public string? DetailedFeedback { get; set; }

        // Navigation properties
        public virtual User? User { get; set; }
        public virtual Assessment? Assessment { get; set; }

        public static UserAssessmentResult Create(Guid userId, Guid assessmentId, decimal score, decimal maxScore, int timeTaken)
        {
            return new UserAssessmentResult
            {
                ResultId = Guid.NewGuid(),
                UserId = userId,
                AssessmentId = assessmentId,
                Score = score,
                MaxScore = maxScore,
                Percentage = (score / maxScore) * 100,
                TimeTakenMinutes = timeTaken,
                StartedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow
            };
        }
    }
}
