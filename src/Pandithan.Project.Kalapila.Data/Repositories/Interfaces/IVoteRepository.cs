using Pandithan.Project.Kalapila.Data.Entities;

namespace Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

public interface IVoteRepository : IRepository<FanCompetorMapping>
{
    Task<bool> HasUserVotedAsync(long userId, long compMapId);
    Task<bool> PushVoteAsync(long userId, long compMapId);
}
