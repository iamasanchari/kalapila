using Microsoft.EntityFrameworkCore;
using Pandithan.Project.Kalapila.Data.Context;
using Pandithan.Project.Kalapila.Data.Entities;
using Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

namespace Pandithan.Project.Kalapila.Data.Repositories.Implementations;

public class UserRepository : Repository<UserDetail>, IUserRepository
{
    public UserRepository(KalapilaDbContext context) : base(context) { }

    public async Task<UserDetail?> GetByUsernameAsync(string username) =>
        await _dbSet.FirstOrDefaultAsync(u => u.UserName == username.Trim());

    public async Task<UserDetail?> ValidateCredentialsAsync(string username, string password) =>
        await _dbSet.FirstOrDefaultAsync(u => u.UserName == username.Trim() && u.Password == password);

    /// <summary>
    /// Mirrors the original Dapper logic:
    ///   - Valid credentials  → return user
    ///   - Username not found → auto-register and return new user
    ///   - Wrong password     → return null (caller sets isValidLogin = false)
    /// </summary>
    public async Task<UserDetail> GetOrCreateUserAsync(string username, string password)
    {
        var existingUser = await ValidateCredentialsAsync(username, password);
        if (existingUser is not null)
            return existingUser;

        var usernameExists = await GetByUsernameAsync(username);
        if (usernameExists is not null)
            // Username taken but wrong password — let the service layer handle
            throw new InvalidOperationException("INVALID_PASSWORD");

        var newUser = new UserDetail { UserName = username.Trim(), Password = password };
        await AddAsync(newUser);
        await SaveChangesAsync();
        return newUser;
    }
}
