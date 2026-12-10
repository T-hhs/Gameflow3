using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace backend.data;

public sealed class gameflowDbFactory : IDesignTimeDbContextFactory<gameflowDb>
{
    public gameflowDb CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var backendDirectory = Directory.Exists(
            Path.Combine(currentDirectory, "backend"))
            ? Path.Combine(currentDirectory, "backend")
            : currentDirectory;
        var environment = Environment.GetEnvironmentVariable(
            "ASPNETCORE_ENVIRONMENT") ?? "Development";

        var configurationBuilder = new ConfigurationBuilder()
            .SetBasePath(backendDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true);

        if (environment == "Development")
        {
            configurationBuilder.AddUserSecrets<gameflowDbFactory>(
                optional: true);
        }

        var configuration = configurationBuilder
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("gameflow3")
            ?? throw new InvalidOperationException(
                "Connection string 'gameflow3' was not found.");

        var options = new DbContextOptionsBuilder<gameflowDb>()
            .UseSqlServer(connectionString)
            .Options;

        return new gameflowDb(options);
    }
}
