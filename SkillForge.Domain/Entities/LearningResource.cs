using System;

namespace SkillForge.Domain.Entities
{
    public class LearningResource
    {
        public Guid ResourceId { get; set; }
        public Guid SourceId { get; set; } // Reference to content source
        public required string Title { get; set; }
        public string? Description { get; set; }
        public string ContentType { get; set; } = "Video"; // Video, Article, Course, Book, Interactive
        public string? URL { get; set; }
        public int DurationMinutes { get; set; }
        public string? DifficultyLevel { get; set; }
        public string? Language { get; set; }
        public decimal Rating { get; set; } // 0-5
        public int ReviewCount { get; set; }
        public decimal Cost { get; set; }
        public string? Currency { get; set; }
        public string? Tags { get; set; } // comma-separated
        public DateTime? PublishedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        public string? ThumbnailURL { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public static LearningResource Create(Guid sourceId, string title, string contentType, string? url = null)
        {
            return new LearningResource
            {
                ResourceId = Guid.NewGuid(),
                SourceId = sourceId,
                Title = title,
                ContentType = contentType,
                URL = url,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
        }
    }

    public class ResourceSkillMapping
    {
        public Guid MappingId { get; set; }
        public Guid ResourceId { get; set; }
        public Guid SkillId { get; set; }
        public decimal RelevanceScore { get; set; } // 0-100
        public string? TeachesLevel { get; set; } // Beginner, Intermediate, Advanced

        // Navigation properties
        public virtual LearningResource? Resource { get; set; }
        public virtual Skill? Skill { get; set; }

        public static ResourceSkillMapping Create(Guid resourceId, Guid skillId, decimal relevanceScore)
        {
            return new ResourceSkillMapping
            {
                MappingId = Guid.NewGuid(),
                ResourceId = resourceId,
                SkillId = skillId,
                RelevanceScore = relevanceScore
            };
        }
    }
}
