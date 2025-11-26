using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using HackathonApp.Data;
using HackathonApp.Data.Services;
using System;
using System.IO;
using System.Threading.Tasks;

namespace HackathonApp.Console
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Build configuration
            IConfigurationRoot? configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Context and import service creation
            DbContextOptionsBuilder<HackathonDbContext> optionsBuilder = new DbContextOptionsBuilder<HackathonDbContext>()
                .UseSqlServer(configuration.GetConnectionString("HackathonDB"));

            using HackathonDbContext dbContext = new HackathonDbContext(optionsBuilder.Options);
            await dbContext.Database.MigrateAsync();

            ProjectImportService importService = new ProjectImportService(dbContext);

            // Event subscription
            importService.DataImported += (inserted, updated, skipped, duration) =>
            {
                System.Console.WriteLine("\n=== Import Summary ===");
                System.Console.WriteLine($"Inserted: {inserted}");
                System.Console.WriteLine($"Updated: {updated}");
                System.Console.WriteLine($"Duration: {duration.TotalSeconds:F2}s");
                System.Console.WriteLine($"Skipped: {skipped}");
            };

            System.Console.WriteLine("Starting XML import...");
            ImportResult result = await importService.ImportFromXmlAsync(
                configuration["FilePaths:XmlFilePath"]
            );

            if (result.Errors.Count > 0)
            {
                System.Console.WriteLine($"\nFirst {Math.Min(5, result.Errors.Count)} errors:");
                foreach (var error in result.Errors.Take(5))
                {
                    System.Console.WriteLine($"- {error}");
                }
                if (result.Errors.Count > 5)
                    System.Console.WriteLine($"... and {result.Errors.Count - 5} more errors");
            }

            System.Console.WriteLine("\nImport completed. Press any key to exit.");
            System.Console.ReadKey();
        }
    }
}