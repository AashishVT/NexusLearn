using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SkillForge.Domain.Entities;
using SkillForge.Domain.Repositories;
using SkillForge.Infrastructure.Data.Contexts;
using SkillForge.Infrastructure.Security;

namespace SkillForge.Infrastructure.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly SkillForgeDbContext _db;

        private readonly ITokenHashService _hasher;

        public TokenRepository(SkillForgeDbContext db, ITokenHashService hasher)
        {
            _db = db;
            _hasher = hasher;
        }

        public async Task<RefreshToken> CreateAsync(Guid userId, string token, DateTime expires)
        {
            var tokenHash = _hasher.Hash(token);
            var rt = new RefreshToken
            {
                RefreshTokenId = Guid.NewGuid(),
                UserId = userId,
                TokenHash = tokenHash,
                Expires = expires,
                Revoked = false,
                CreatedAt = DateTime.UtcNow
            };
            _db.RefreshTokens.Add(rt);
            await _db.SaveChangesAsync();
            return rt;
        }

        public async Task<RefreshToken> GetByTokenAsync(string token)
        {
            var tokenHash = _hasher.Hash(token);
            return await _db.RefreshTokens.FirstOrDefaultAsync(r => r.TokenHash == tokenHash);
        }

        public async Task RevokeAsync(Guid refreshTokenId)
        {
            var rt = await _db.RefreshTokens.FindAsync(refreshTokenId);
            if (rt == null) return;
            rt.Revoked = true;
            _db.RefreshTokens.Update(rt);
            await _db.SaveChangesAsync();
        }
    }
}
