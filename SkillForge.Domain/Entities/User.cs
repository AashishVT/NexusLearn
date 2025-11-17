using System;
using System.Collections.Generic;

namespace SkillForge.Domain.Entities
{
    public class User
    {
        public Guid UserId { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation properties
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

        private User() { }

        public static User Create(string email, string passwordHash, string firstName, string lastName)
        {
            return new User
            {
                UserId = Guid.NewGuid(),
                Email = email,
                PasswordHash = passwordHash,
                FirstName = firstName,
                LastName = lastName,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void UpdateName(string first, string last)
        {
            FirstName = first;
            LastName = last;
        }
    }
}