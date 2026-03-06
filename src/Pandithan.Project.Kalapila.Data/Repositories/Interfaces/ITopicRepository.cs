using Pandithan.Project.Kalapila.Data.Entities;

namespace Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

public interface ITopicRepository : IRepository<TopicDetail>
{
    Task<TopicDetail?> GetTopicWithCompetorsAsync(long topicId);
    Task<IEnumerable<TopicDetail>> GetAllTopicsWithCompetorsAsync();
    Task<TopicDetail?> GetByNameAsync(string topicName);
    Task<long> CreateTopicAsync(string topicName, long createdUserId);
}
