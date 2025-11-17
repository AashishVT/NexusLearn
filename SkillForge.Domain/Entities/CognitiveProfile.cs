using System;

namespace SkillForge.Domain.Entities
{
    public class CognitiveProfile
    {
        public Guid ProfileId { get; set; }
        public Guid UserId { get; set; }
        public string? LearningStyle { get; set; } // Visual, Auditory, Kinesthetic, Reading/Writing
        public string? PreferredPace { get; set; } // Fast, Medium, Slow
        public int AttentionSpanMinutes { get; set; }
        public string? BestLearningTime { get; set; } // Morning, Afternoon, Evening, Night
        public decimal MemoryRetentionScore { get; set; } // 0-100
        public string? ProblemSolvingStyle { get; set; } // Analytical, Creative, Practical
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual User? User { get; set; }

        public static CognitiveProfile Create(Guid userId, string? learningStyle = null)
        {
            return new CognitiveProfile
            {
                ProfileId = Guid.NewGuid(),
                UserId = userId,
                LearningStyle = learningStyle,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
