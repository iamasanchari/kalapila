using Microsoft.EntityFrameworkCore;
using Pandithan.Project.Kalapila.Data.Context;
using Pandithan.Project.Kalapila.Data.Entities;
using Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

namespace Pandithan.Project.Kalapila.Data.Repositories.Implementations;

public class CompetorRepository : Repository<CompetorDetail>, ICompetorRepository
{
    public CompetorRepository(KalapilaDbContext context) : base(context) { }

    public async Task<CompetorDetail?> GetByNameAsync(string competorName) =>
        await _dbSet.FirstOrDefaultAsync(c => c.CompetorName == competorName);

    public async Task<long> GetOrCreateCompetorAsync(string competorName, long createdUserId)
    {
        var existing = await GetByNameAsync(competorName);
        if (existing is not null)
            return existing.CompetorId;

        var competor = new CompetorDetail
        {
            CompetorName = competorName,
            IsActive = true,
            CreatedUserId = createdUserId,
            CreatedTrackDate = DateTime.UtcNow
        };

        await AddAsync(competor);
        await SaveChangesAsync();
        return competor.CompetorId;
    }

    public async Task<IEnumerable<CompetorTopicMapping>> GetCompetorsByTopicAsync(long topicId) =>
        await _context.CompetorTopicMappings
            .Include(m => m.Competor)
            .Include(m => m.FanVotes)
            .Where(m => m.TopicId == topicId)
            .ToListAsync();

    public async Task MapCompetorToTopicAsync(long topicId, long competorId)
    {
        var mapping = new CompetorTopicMapping
        {
            TopicId = topicId,
            CompetorId = competorId,
            CreateTrackDate = DateTime.UtcNow
        };

        await _context.CompetorTopicMappings.AddAsync(mapping);
        await SaveChangesAsync();
    }
}
