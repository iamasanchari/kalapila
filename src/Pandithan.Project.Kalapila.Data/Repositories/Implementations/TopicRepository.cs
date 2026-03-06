using Microsoft.EntityFrameworkCore;
using Pandithan.Project.Kalapila.Data.Context;
using Pandithan.Project.Kalapila.Data.Entities;
using Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

namespace Pandithan.Project.Kalapila.Data.Repositories.Implementations;

public class TopicRepository : Repository<TopicDetail>, ITopicRepository
{
    public TopicRepository(KalapilaDbContext context) : base(context) { }

    public async Task<TopicDetail?> GetTopicWithCompetorsAsync(long topicId) =>
        await _dbSet
            .Include(t => t.CompetorMappings)
                .ThenInclude(m => m.Competor)
            .Include(t => t.CompetorMappings)
                .ThenInclude(m => m.FanVotes)
            .FirstOrDefaultAsync(t => t.TopicId == topicId);

    public async Task<IEnumerable<TopicDetail>> GetAllTopicsWithCompetorsAsync() =>
        await _dbSet
            .Include(t => t.CompetorMappings)
                .ThenInclude(m => m.Competor)
            .Include(t => t.CompetorMappings)
                .ThenInclude(m => m.FanVotes)
            .ToListAsync();

    public async Task<TopicDetail?> GetByNameAsync(string topicName) =>
        await _dbSet.FirstOrDefaultAsync(t => t.TopicName == topicName);

    public async Task<long> CreateTopicAsync(string topicName, long createdUserId)
    {
        var existing = await GetByNameAsync(topicName);
        if (existing is not null)
            return 0; // Signals "already exists" — same as original Dapper logic

        var topic = new TopicDetail
        {
            TopicName = topicName,
            IsActive = true,
            CreatedUserId = createdUserId,
            CreatedTrackDate = DateTime.UtcNow
        };

        await AddAsync(topic);
        await SaveChangesAsync();
        return topic.TopicId;
    }
}
