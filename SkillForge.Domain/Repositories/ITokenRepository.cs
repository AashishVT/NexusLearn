using System.Threading.Tasks;

namespace SkillForge.Domain.Repositories
{
    public interface ITokenRepository
    {
        Task<SkillForge.Domain.Entities.RefreshToken> CreateAsync(System.Guid userId, string token, System.DateTime expires);
        Task<SkillForge.Domain.Entities.RefreshToken> GetByTokenAsync(string token);
        Task RevokeAsync(System.Guid refreshTokenId);
    }
}
