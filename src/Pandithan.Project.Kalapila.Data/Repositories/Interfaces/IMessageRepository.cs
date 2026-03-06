using Pandithan.Project.Kalapila.Data.Entities;

namespace Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

public interface IMessageRepository : IRepository<MessageLog>
{
    Task<IEnumerable<MessageLog>> GetMessagesByTopicAsync(long topicId);
    Task<bool> PushMessageAsync(long senderId, long topicId, string content);
}
