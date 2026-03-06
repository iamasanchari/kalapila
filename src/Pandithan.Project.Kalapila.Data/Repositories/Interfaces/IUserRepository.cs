using Pandithan.Project.Kalapila.Data.Entities;

namespace Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

public interface IUserRepository : IRepository<UserDetail>
{
    Task<UserDetail?> GetByUsernameAsync(string username);
    Task<UserDetail?> ValidateCredentialsAsync(string username, string password);
    Task<UserDetail> GetOrCreateUserAsync(string username, string password);
}
