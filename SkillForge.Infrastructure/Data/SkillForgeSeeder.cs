using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SkillForge.Domain.Entities;
using SkillForge.Infrastructure.Data.Contexts;

namespace SkillForge.Infrastructure.Data
{
    public class SkillForgeSeeder
    {
        private readonly SkillForgeDbContext _context;

        public SkillForgeSeeder(SkillForgeDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await _context.Database.MigrateAsync();

            // Seed Skills
            if (!await _context.Skills.AnyAsync())
            {
                var skills = new List<Skill>
                {
                    Skill.Create("C#", "Programming", 7, 80, "Learn C# fundamentals and advanced concepts"),
                    Skill.Create(".NET", "Programming", 7, 100, "Master .NET framework and Core"),
                    Skill.Create("Azure", "Cloud", 6, 60, "Cloud computing with Microsoft Azure"),
                    Skill.Create("SQL", "Database", 6, 50, "Relational database design and queries"),
                    Skill.Create("Web Development", "Frontend", 7, 120, "HTML, CSS, JavaScript, and frameworks"),
                    Skill.Create("Docker", "DevOps", 5, 40, "Container orchestration and deployment"),
                    Skill.Create("Kubernetes", "DevOps", 8, 80, "Advanced container orchestration"),
                    Skill.Create("Machine Learning", "AI/ML", 9, 150, "ML algorithms and model training"),
                    Skill.Create("Python", "Programming", 6, 70, "Python for data science and backend"),
                    Skill.Create("Communication", "Soft Skills", 5, 20, "Effective communication skills")
                };

                await _context.Skills.AddRangeAsync(skills);
                await _context.SaveChangesAsync();

                // Seed Assessments
                var sqlSkill = skills[3]; // SQL skill
                var assessment = Assessment.Create(sqlSkill.SkillId, "SQL Fundamentals Quiz", Guid.Empty, "Basic SQL assessment");
                assessment.PassingScore = 70;
                assessment.EstimatedDurationMinutes = 30;

                var questions = new List<AssessmentQuestion>
                {
                    AssessmentQuestion.Create(assessment.AssessmentId, "What does SQL stand for?", "MultipleChoice", 10, 1),
                    AssessmentQuestion.Create(assessment.AssessmentId, "Which keyword is used to retrieve data?", "MultipleChoice", 10, 2),
                    AssessmentQuestion.Create(assessment.AssessmentId, "What is a PRIMARY KEY?", "MultipleChoice", 10, 3),
                    AssessmentQuestion.Create(assessment.AssessmentId, "Write a query to select all from users", "Coding", 20, 4)
                };

                assessment.Questions = questions;
                await _context.Assessments.AddAsync(assessment);
                await _context.SaveChangesAsync();
            }

            await _context.SaveChangesAsync();
        }
    }
}
