using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pandithan.Project.Kalapila.Data.Context;
using Pandithan.Project.Kalapila.Data.Repositories.Implementations;
using Pandithan.Project.Kalapila.Data.Repositories.Interfaces;
using Pandithan.Project.Kalapila.Data.Services;

namespace Pandithan.Project.Kalapila.Data.Extensions;

public enum DatabaseProvider
{
    SqlServer,
    MySql
}

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Kalapila data layer.
    /// Set <c>DatabaseProvider:Type</c> in appsettings.json to "SqlServer" or "MySql".
    /// Connection string key: "DefaultConnection".
    /// </summary>
    public static IServiceCollection AddKalapilaData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var providerName = configuration["DatabaseProvider:Type"] ?? "SqlServer";
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        var provider = Enum.TryParse<DatabaseProvider>(providerName, ignoreCase: true, out var parsed)
            ? parsed
            : DatabaseProvider.SqlServer;

        services.AddDbContext<KalapilaDbContext>(options =>
        {
            switch (provider)
            {
                case DatabaseProvider.MySql:
                    var serverVersion = ServerVersion.AutoDetect(connectionString);
                    options.UseMySql(connectionString, serverVersion,
                        mysql => mysql.MigrationsAssembly("Pandithan.Project.Kalapila.Data"));
                    break;

                case DatabaseProvider.SqlServer:
                default:
                    options.UseSqlServer(connectionString,
                        sql => sql.MigrationsAssembly("Pandithan.Project.Kalapila.Data"));
                    break;
            }
        });

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITopicRepository, TopicRepository>();
        services.AddScoped<ICompetorRepository, CompetorRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IVoteRepository, VoteRepository>();

        // Application service
        services.AddScoped<KalaPilaService>();

        return services;
    }
}
