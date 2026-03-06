using Microsoft.EntityFrameworkCore;
using Pandithan.Project.Kalapila.Data.Context;
using Pandithan.Project.Kalapila.Data.Entities;
using Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

namespace Pandithan.Project.Kalapila.Data.Repositories.Implementations;

public class MessageRepository : Repository<MessageLog>, IMessageRepository
{
    public MessageRepository(KalapilaDbContext context) : base(context) { }

    public async Task<IEnumerable<MessageLog>> GetMessagesByTopicAsync(long topicId) =>
        await _dbSet
            .Include(m => m.Sender)
            .Include(m => m.Topic)
            .Where(m => m.TopicId == topicId && m.Topic != null && m.Topic.IsActive)
            .OrderBy(m => m.TrackTimeLog)
            .ToListAsync();

    public async Task<bool> PushMessageAsync(long senderId, long topicId, string content)
    {
        try
        {
            var message = new MessageLog
            {
                SenderId = senderId,
                TopicId = topicId,
                MessgeContent = content,
                TrackTimeLog = DateTime.UtcNow
            };

            await AddAsync(message);
            await SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
