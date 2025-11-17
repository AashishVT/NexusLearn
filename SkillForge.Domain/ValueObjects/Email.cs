using System;

namespace SkillForge.Domain.ValueObjects
{
    public record Email
    {
        public string Value { get; init; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email cannot be empty.");

            // Minimal validation — expand as needed
            if (!value.Contains("@"))
                throw new ArgumentException("Invalid email format.");

            Value = value.Trim().ToLowerInvariant();
        }

        public override string ToString() => Value;
    }
}