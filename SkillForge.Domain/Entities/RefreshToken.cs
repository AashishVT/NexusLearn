using System;

namespace SkillForge.Domain.Entities
{
    public class RefreshToken
    {
        public Guid RefreshTokenId { get; set; }
        public Guid UserId { get; set; }
        // Store hashed token for security
        public string TokenHash { get; set; }
        public DateTime Expires { get; set; }
        public bool Revoked { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public virtual User? User { get; set; }
    }
}
