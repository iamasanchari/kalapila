using Pandithan.Project.Kalapila.Data.Entities;

namespace Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

public interface ICompetorRepository : IRepository<CompetorDetail>
{
    Task<CompetorDetail?> GetByNameAsync(string competorName);
    Task<long> GetOrCreateCompetorAsync(string competorName, long createdUserId);
    Task<IEnumerable<CompetorTopicMapping>> GetCompetorsByTopicAsync(long topicId);
    Task MapCompetorToTopicAsync(long topicId, long competorId);
}
