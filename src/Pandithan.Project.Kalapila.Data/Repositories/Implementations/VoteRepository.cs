using Microsoft.EntityFrameworkCore;
using Pandithan.Project.Kalapila.Data.Context;
using Pandithan.Project.Kalapila.Data.Entities;
using Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

namespace Pandithan.Project.Kalapila.Data.Repositories.Implementations;

public class VoteRepository : Repository<FanCompetorMapping>, IVoteRepository
{
    public VoteRepository(KalapilaDbContext context) : base(context) { }

    public async Task<bool> HasUserVotedAsync(long userId, long compMapId) =>
        await _dbSet.AnyAsync(f => f.UserId == userId && f.CompMapid == compMapId);

    public async Task<bool> PushVoteAsync(long userId, long compMapId)
    {
        if (await HasUserVotedAsync(userId, compMapId))
            return false; // Already voted

        var vote = new FanCompetorMapping
        {
            UserId = userId,
            CompMapid = compMapId,
            VotedDate = DateTime.UtcNow
        };

        await AddAsync(vote);
        await SaveChangesAsync();
        return true;
    }
}
