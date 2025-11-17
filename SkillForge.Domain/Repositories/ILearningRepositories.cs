using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SkillForge.Domain.Entities;

namespace SkillForge.Domain.Repositories
{
    public interface ISkillRepository
    {
        Task<Skill?> GetByIdAsync(Guid skillId);
        Task<Skill?> GetByNameAsync(string skillName);
        Task<IEnumerable<Skill>> GetAllAsync();
        Task<IEnumerable<Skill>> GetByCategoryAsync(string category);
        Task AddAsync(Skill skill);
        Task UpdateAsync(Skill skill);
        Task DeleteAsync(Guid skillId);
    }

    public interface ILearningPathRepository
    {
        Task<LearningPath?> GetByIdAsync(Guid pathId);
        Task<IEnumerable<LearningPath>> GetByUserIdAsync(Guid userId);
        Task<IEnumerable<LearningPath>> GetActivePathsAsync(Guid userId);
        Task AddAsync(LearningPath path);
        Task UpdateAsync(LearningPath path);
        Task DeleteAsync(Guid pathId);
        Task<LearningPathStep?> GetStepByIdAsync(Guid stepId);
        Task AddStepAsync(LearningPathStep step);
    }

    public interface IAssessmentRepository
    {
        Task<Assessment?> GetByIdAsync(Guid assessmentId);
        Task<IEnumerable<Assessment>> GetBySkillIdAsync(Guid skillId);
        Task<IEnumerable<Assessment>> GetAllAsync();
        Task AddAsync(Assessment assessment);
        Task UpdateAsync(Assessment assessment);
        Task DeleteAsync(Guid assessmentId);
        Task<IEnumerable<UserAssessmentResult>> GetResultsByUserIdAsync(Guid userId);
        Task<UserAssessmentResult?> GetResultByIdAsync(Guid resultId);
        Task AddResultAsync(UserAssessmentResult result);
    }

    public interface ICognitiveProfileRepository
    {
        Task<CognitiveProfile?> GetByUserIdAsync(Guid userId);
        Task AddAsync(CognitiveProfile profile);
        Task UpdateAsync(CognitiveProfile profile);
    }

    public interface IUserSkillRepository
    {
        Task<UserSkill?> GetByUserAndSkillAsync(Guid userId, Guid skillId);
        Task<IEnumerable<UserSkill>> GetByUserIdAsync(Guid userId);
        Task AddAsync(UserSkill userSkill);
        Task UpdateAsync(UserSkill userSkill);
    }
}
