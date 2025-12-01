using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace Infrastructure.Persistence;

public class EvaluacionDocenteDbContextFactory : IDesignTimeDbContextFactory<EvaluacionDocenteDbContext>
{
    public EvaluacionDocenteDbContext CreateDbContext(string[] args)
    {
        // This logic helps to correctly locate the appsettings.Development.json file
        // from the WebAPI project, ensuring that the design-time database operations
        // use the same connection string as the application at runtime.
        var basePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "WebAPI"));
        
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.Development.json")
            .Build();

        var connectionString = configuration.GetConnectionString("Database");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'Database' not found.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<EvaluacionDocenteDbContext>();
        optionsBuilder.UseNpgsql(connectionString, b => b.MigrationsAssembly("Infrastructure"));

        return new EvaluacionDocenteDbContext(optionsBuilder.Options);
    }
}
