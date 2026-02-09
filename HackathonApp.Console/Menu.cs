using HackathonApp.Data;
using HackathonApp.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace HackathonApp.Console
{
    public class Menu
    {
        private readonly HackathonDbContext _context;
        private readonly ProjectImportService _importService;
        private readonly ProjectQueryService _queryService;
        private readonly IConfiguration _configuration;

        public Menu(HackathonDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _importService = new ProjectImportService(_context);
            _queryService = new ProjectQueryService(_context, configuration["FilePaths:OutputDirectory"]);
            
            // Subscribe to import event
            _importService.DataImported += (inserted, updated, skipped, duration) =>
            {
                System.Console.WriteLine($"\n Import completed in {duration.TotalSeconds:F2}s");
                System.Console.WriteLine($"   Inserted: {inserted}");
                System.Console.WriteLine($"   Updated: {updated}");
                System.Console.WriteLine($"   Skipped: {skipped}");
            };
        }

        public async Task RunAsync()
        {
            while (true)
            {
                DisplayMenu();
                string choice = System.Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await ImportXmlAsync();
                        break;
                    case "2":
                        await RunSimpleQueriesAsync();
                        break;
                    case "3":
                        await RunMediumQueriesAsync();
                        break;
                    case "4":
                        await RunComplexQueriesAsync();
                        break;
                    case "5":
                        await ExportAllQueriesToJsonAsync();
                        break;
                    case "6":
                        System.Console.WriteLine("(Exiting)");
                        return;
                    default:
                        System.Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                System.Console.WriteLine("\nPress any key to continue...");
                System.Console.ReadKey();
                System.Console.Clear();
            }
        }

        private void DisplayMenu()
        {
            System.Console.WriteLine("==========================================");
            System.Console.WriteLine("    Hackathon Results Management System   ");
            System.Console.WriteLine("==========================================");
            System.Console.WriteLine();
            System.Console.WriteLine("1. Import XML to Database");
            System.Console.WriteLine("2. Run Simple LINQ Queries");
            System.Console.WriteLine("3. Run Medium LINQ Queries");
            System.Console.WriteLine("4. Run Complex LINQ Queries");
            System.Console.WriteLine("5. Export All Queries to JSON");
            System.Console.WriteLine("6. Exit");
            System.Console.WriteLine();
            System.Console.Write("Enter your choice: ");
        }

        private async Task ImportXmlAsync()
        {
            System.Console.WriteLine("\n--- Importing XML ---");
            string xmlPath = _configuration["FilePaths:XmlFilePath"];
            
            if (!File.Exists(xmlPath))
            {
                System.Console.WriteLine($"XML file not found: {xmlPath}");
                return;
            }

            System.Console.WriteLine($"Loading from: {Path.GetFullPath(xmlPath)}");
            ImportResult result = await _importService.ImportFromXmlAsync(xmlPath);

            if (result.Errors.Count > 0)
            {
                System.Console.WriteLine($"\nFirst {Math.Min(5, result.Errors.Count)} errors:");
                foreach (string error in result.Errors.Take(5))
                {
                    System.Console.WriteLine($"  - {error}");
                }
                if (result.Errors.Count > 5)
                    System.Console.WriteLine($"  ... and {result.Errors.Count - 5} more");
            }
        }

        private async Task RunSimpleQueriesAsync()
        {
            System.Console.WriteLine("\n--- Simple Queries ---");
            
            List<Data.Models.Project> neuralNova = await _queryService.GetProjectsByTeamAsync("NeuralNova");
            System.Console.WriteLine($"1. NeuralNova projects: {neuralNova.Count}");

            List<Data.Models.Project> dateProjects = await _queryService.GetProjectsByDateAsync(new DateOnly(2025, 10, 12));
            System.Console.WriteLine($"2. Projects on 2025-10-12: {dateProjects.Count}");

            List<Data.Models.Project> aiMlProjects = await _queryService.GetProjectsByCategoryAsync("AI-ML");
            System.Console.WriteLine($"3. AI-ML projects: {aiMlProjects.Count}");

            List<Data.Models.Project> highScorers = await _queryService.GetHighScoringProjectsAsync(90m);
            System.Console.WriteLine($"4. Projects with Score > 90: {highScorers.Count}");

            List<Data.Models.Project> top5 = await _queryService.GetTop5HighestScoringProjectsAsync();
            System.Console.WriteLine($"5. Top 5 highest scores:");
            foreach (Data.Models.Project p in top5)
                System.Console.WriteLine($"   - {p.TeamName}: {p.Score}");
        }

        private async Task RunMediumQueriesAsync()
        {
            System.Console.WriteLine("\n--- Medium Queries ---");

            List<Data.Models.Project> year2024 = await _queryService.GetProjectsInYear2024Async();
            System.Console.WriteLine($"6. Projects in 2024: {year2024.Count}");

            List<Data.Models.Project> healthTech = await _queryService.GetHealthTechHighScorersAsync();
            System.Console.WriteLine($"7. HealthTech > 85: {healthTech.Count}");

            List<Data.Models.Project> sorted = await _queryService.GetProjectsSortedAsync();
            System.Console.WriteLine($"8. First sorted project: {sorted.FirstOrDefault()?.TeamName}");
            
            List<CategoryCountResult> categoryCounts = await _queryService.GetProjectCountPerCategoryAsync();
            System.Console.WriteLine($"9. Projects per category:");
            foreach (CategoryCountResult c in categoryCounts)
                System.Console.WriteLine($"   - {c.Category}: {c.Count}");

            List<Data.Models.Project> byteForgeTop3 = await _queryService.GetTop3ByteForgeProjectsAsync();
            System.Console.WriteLine($"10. ByteForge top 3: {byteForgeTop3.Count}");
        }

        private async Task RunComplexQueriesAsync()
        {
            System.Console.WriteLine("\n--- Complex Queries ---");

            List<CategoryAverageResult> catAvg = await _queryService.GetCategoryAveragesAsync();
            System.Console.WriteLine($"11. Category averages:");
            foreach (CategoryAverageResult a in catAvg)
                System.Console.WriteLine($"   - {a.Category}: {a.AverageScore:F1}");

            List<Data.Models.Project> aboveCatAvg = await _queryService.GetProjectsAboveCategoryAverageAsync();
            System.Console.WriteLine($"12. Projects above category avg: {aboveCatAvg.Count}");

            List<Data.Models.Project> aiHighScore = await _queryService.GetAIProjectsWithHighScoreAsync();
            System.Console.WriteLine($"13. AI projects with Score > 92: {aiHighScore.Count}");

            List<Data.Models.Project> top5PerCat = await _queryService.GetTop5PerCategoryAsync();
            System.Console.WriteLine($"14. Top 5 per category (total): {top5PerCat.Count}");

            List<Data.Models.Project> aboveGlobalAvg = await _queryService.GetProjectsAboveGlobalAverageAsync();
            System.Console.WriteLine($"15. Projects > global avg with > 4 members: {aboveGlobalAvg.Count}");
        }

        private async Task ExportAllQueriesToJsonAsync()
        {
            System.Console.WriteLine("\n--- Exporting All Queries to JSON ---");
            await _queryService.ExportAllQueriesToJsonAsync();
            System.Console.WriteLine($"All files exported to {_configuration["FilePaths:OutputDirectory"]}");
        }
    }
}