using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SkillForge.Domain.Entities;
using SkillForge.Domain.Repositories;
using SkillForge.Infrastructure.Data.Contexts;

namespace SkillForge.Infrastructure.Repositories
{
    public class SkillRepository : ISkillRepository
    {
        private readonly SkillForgeDbContext _context;

        public SkillRepository(SkillForgeDbContext context)
        {
            _context = context;
        }

        public async Task<Skill?> GetByIdAsync(Guid skillId)
        {
            return await _context.Skills
                .Include(s => s.ChildSkills)
                .FirstOrDefaultAsync(s => s.SkillId == skillId);
        }

        public async Task<Skill?> GetByNameAsync(string skillName)
        {
            return await _context.Skills
                .FirstOrDefaultAsync(s => s.SkillName == skillName);
        }

        public async Task<IEnumerable<Skill>> GetAllAsync()
        {
            return await _context.Skills.ToListAsync();
        }

        public async Task<IEnumerable<Skill>> GetByCategoryAsync(string category)
        {
            return await _context.Skills
                .Where(s => s.Category == category)
                .ToListAsync();
        }

        public async Task AddAsync(Skill skill)
        {
            await _context.Skills.AddAsync(skill);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Skill skill)
        {
            skill.UpdatedAt = DateTime.UtcNow;
            _context.Skills.Update(skill);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid skillId)
        {
            var skill = await GetByIdAsync(skillId);
            if (skill != null)
            {
                _context.Skills.Remove(skill);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class LearningPathRepository : ILearningPathRepository
    {
        private readonly SkillForgeDbContext _context;

        public LearningPathRepository(SkillForgeDbContext context)
        {
            _context = context;
        }

        public async Task<LearningPath?> GetByIdAsync(Guid pathId)
        {
            return await _context.LearningPaths
                .Include(lp => lp.Steps)
                .ThenInclude(s => s.Skill)
                .FirstOrDefaultAsync(lp => lp.PathId == pathId);
        }

        public async Task<IEnumerable<LearningPath>> GetByUserIdAsync(Guid userId)
        {
            return await _context.LearningPaths
                .Where(lp => lp.UserId == userId)
                .Include(lp => lp.Steps)
                .ToListAsync();
        }

        public async Task<IEnumerable<LearningPath>> GetActivePathsAsync(Guid userId)
        {
            return await _context.LearningPaths
                .Where(lp => lp.UserId == userId && lp.Status == "Active")
                .Include(lp => lp.Steps)
                .ToListAsync();
        }

        public async Task AddAsync(LearningPath path)
        {
            await _context.LearningPaths.AddAsync(path);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(LearningPath path)
        {
            path.LastUpdatedAt = DateTime.UtcNow;
            _context.LearningPaths.Update(path);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid pathId)
        {
            var path = await GetByIdAsync(pathId);
            if (path != null)
            {
                _context.LearningPaths.Remove(path);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<LearningPathStep?> GetStepByIdAsync(Guid stepId)
        {
            return await _context.LearningPathSteps
                .Include(s => s.Skill)
                .FirstOrDefaultAsync(s => s.StepId == stepId);
        }

        public async Task AddStepAsync(LearningPathStep step)
        {
            await _context.LearningPathSteps.AddAsync(step);
            await _context.SaveChangesAsync();
        }
    }

    public class AssessmentRepository : IAssessmentRepository
    {
        private readonly SkillForgeDbContext _context;

        public AssessmentRepository(SkillForgeDbContext context)
        {
            _context = context;
        }

        public async Task<Assessment?> GetByIdAsync(Guid assessmentId)
        {
            return await _context.Assessments
                .Include(a => a.Questions)
                .FirstOrDefaultAsync(a => a.AssessmentId == assessmentId);
        }

        public async Task<IEnumerable<Assessment>> GetBySkillIdAsync(Guid skillId)
        {
            return await _context.Assessments
                .Where(a => a.SkillId == skillId && a.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Assessment>> GetAllAsync()
        {
            return await _context.Assessments
                .Where(a => a.IsActive)
                .ToListAsync();
        }

        public async Task AddAsync(Assessment assessment)
        {
            await _context.Assessments.AddAsync(assessment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Assessment assessment)
        {
            _context.Assessments.Update(assessment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid assessmentId)
        {
            var assessment = await GetByIdAsync(assessmentId);
            if (assessment != null)
            {
                _context.Assessments.Remove(assessment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<UserAssessmentResult>> GetResultsByUserIdAsync(Guid userId)
        {
            return await _context.UserAssessmentResults
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CompletedAt)
                .ToListAsync();
        }

        public async Task<UserAssessmentResult?> GetResultByIdAsync(Guid resultId)
        {
            return await _context.UserAssessmentResults
                .FirstOrDefaultAsync(r => r.ResultId == resultId);
        }

        public async Task AddResultAsync(UserAssessmentResult result)
        {
            await _context.UserAssessmentResults.AddAsync(result);
            await _context.SaveChangesAsync();
        }
    }

    public class CognitiveProfileRepository : ICognitiveProfileRepository
    {
        private readonly SkillForgeDbContext _context;

        public CognitiveProfileRepository(SkillForgeDbContext context)
        {
            _context = context;
        }

        public async Task<CognitiveProfile?> GetByUserIdAsync(Guid userId)
        {
            return await _context.CognitiveProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == userId);
        }

        public async Task AddAsync(CognitiveProfile profile)
        {
            await _context.CognitiveProfiles.AddAsync(profile);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CognitiveProfile profile)
        {
            profile.UpdatedAt = DateTime.UtcNow;
            _context.CognitiveProfiles.Update(profile);
            await _context.SaveChangesAsync();
        }
    }

    public class UserSkillRepository : IUserSkillRepository
    {
        private readonly SkillForgeDbContext _context;

        public UserSkillRepository(SkillForgeDbContext context)
        {
            _context = context;
        }

        public async Task<UserSkill?> GetByUserAndSkillAsync(Guid userId, Guid skillId)
        {
            return await _context.UserSkills
                .FirstOrDefaultAsync(us => us.UserId == userId && us.SkillId == skillId);
        }

        public async Task<IEnumerable<UserSkill>> GetByUserIdAsync(Guid userId)
        {
            return await _context.UserSkills
                .Where(us => us.UserId == userId)
                .Include(us => us.Skill)
                .ToListAsync();
        }

        public async Task AddAsync(UserSkill userSkill)
        {
            await _context.UserSkills.AddAsync(userSkill);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UserSkill userSkill)
        {
            _context.UserSkills.Update(userSkill);
            await _context.SaveChangesAsync();
        }
    }
}
