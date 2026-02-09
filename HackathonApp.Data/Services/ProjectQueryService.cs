using HackathonApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace HackathonApp.Data.Services
{
    public class ProjectQueryService
    {
        private readonly HackathonDbContext _context;
        private readonly string _outputDirectory;

        public ProjectQueryService(HackathonDbContext context, string outputDirectory)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _outputDirectory = outputDirectory ?? throw new ArgumentNullException(nameof(outputDirectory));
            Directory.CreateDirectory(_outputDirectory); // Ensure output folder exists
        }

        // LINQ ==========================================

            // NeuralNova
        public async Task<List<Project>> GetProjectsByTeamAsync(string teamName)
        {
            return await _context.Projects
                .Where(p => p.TeamName == teamName)
                .ToListAsync();
        }

        // 2025-10-12
        public async Task<List<Project>> GetProjectsByDateAsync(DateOnly date)
        {
            return await _context.Projects
                .Where(p => p.EventDate == date)
                .ToListAsync();
        }

        // AI-ML
        public async Task<List<Project>> GetProjectsByCategoryAsync(string category)
        {
            return await _context.Projects
                .Where(p => p.Category == category)
                .ToListAsync();
        }

        //  Score > 90
        public async Task<List<Project>> GetHighScoringProjectsAsync(decimal minScore)
        {
            return await _context.Projects
                .Where(p => p.Score > minScore)
                .ToListAsync();
        }

        // Top 5
        public async Task<List<Project>> GetTop5HighestScoringProjectsAsync()
        {
            return await _context.Projects
                .OrderByDescending(p => p.Score)
                .Take(5)
                .ToListAsync();
        }

        // ==========================================

        //  between 2024-01-01 and 2024-12-31 
        public async Task<List<Project>> GetProjectsInYear2024Async()
        {
            DateOnly startDate = new DateOnly(2024, 1, 1);
            DateOnly endDate = new DateOnly(2024, 12, 31);

            IQueryable<Project> query = from p in _context.Projects
                        where p.EventDate >= startDate && p.EventDate <= endDate
                        select p;

            return await query.ToListAsync();
        }

        // HealthTech, score > 85
        public async Task<List<Project>> GetHealthTechHighScorersAsync()
        {
            return await _context.Projects
                .Where(p => p.Category == "HealthTech" && p.Score > 85)
                .ToListAsync();
        }

        // EventDate ascending, score descending
        public async Task<List<Project>> GetProjectsSortedAsync()
        {
            return await _context.Projects
                .OrderBy(p => p.EventDate)
                .ThenByDescending(p => p.Score)
                .ToListAsync();
        }

        // project count
        public async Task<List<CategoryCountResult>> GetProjectCountPerCategoryAsync()
        {
            IQueryable<CategoryCountResult> query = from p in _context.Projects
                        group p by p.Category into g
                        select new CategoryCountResult
                        {
                            Category = g.Key,
                            Count = g.Count()
                        };

            return await query.ToListAsync();
        }

        // top 3 ByteForge
        public async Task<List<Project>> GetTop3ByteForgeProjectsAsync()
        {
            IQueryable<Project> query = (from p in _context.Projects
                         where p.TeamName == "ByteForge"
                         orderby p.Score descending
                         select p).Take(3);

            return await query.ToListAsync();
        }

        // ==========================================

        // avg score per category
        public async Task<List<CategoryAverageResult>> GetCategoryAveragesAsync()
        {
            return await _context.Projects
                .GroupBy(p => p.Category)
                .Select(g => new CategoryAverageResult
                {
                    Category = g.Key,
                    AverageScore = g.Average(p => p.Score)
                })
                .ToListAsync();
        }

        // SmartCity/Energy, score >= category avg

        public async Task<List<Project>> GetProjectsAboveCategoryAverageAsync()
        {
            List<CategoryAverageResult> categoryAverages = await GetCategoryAveragesAsync();

            List<Project> relevantProjects = await _context.Projects
                .Where(p => p.Category == "SmartCity" || p.Category == "Energy")
                .ToListAsync();

            return relevantProjects
                .Where(p => p.Score >= (categoryAverages
                    .FirstOrDefault(ca => ca.Category == p.Category)?.AverageScore ?? 0m))
                .ToList();
        }


        // ProjectName  "AI", score > 92
        public async Task<List<Project>> GetAIProjectsWithHighScoreAsync()
        {
            return await _context.Projects
                .Where(p => p.ProjectName.ToLower().Contains("ai") && p.Score > 92)
                .ToListAsync();
        }

        // top 5 by score in each category
        public async Task<List<Project>> GetTop5PerCategoryAsync()
        {
            List<string> categories = await _context.Projects
                .Select(p => p.Category)
                .Distinct()
                .ToListAsync();

            List<Project> result = new List<Project>();
            foreach (string category in categories)
            {
                List<Project> top5 = await _context.Projects
                    .Where(p => p.Category == category)
                    .OrderByDescending(p => p.Score)
                    .Take(5)
                    .ToListAsync();

                result.AddRange(top5);
            }

            return result;
        }

        // team Members >= 5, score > global avg 
        public async Task<List<Project>> GetProjectsAboveGlobalAverageAsync()
        {
            decimal globalAverage = await _context.Projects.AverageAsync(p => p.Score);

            IQueryable<Project> query = from p in _context.Projects
                        where p.Members >= 5 && p.Score > globalAverage
                        select p;

            return await query.ToListAsync();
        }

        // JSON ==========================================

        /// <summary>
        /// Executes all 15 queries and exports results to separate JSON files.
        /// </summary>
        public async Task ExportAllQueriesToJsonAsync()
        {
            JsonSerializerOptions? serializerOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            // ==========
            await ExportQueryToJsonAsync("q01", "neuralnova.json",
                () => GetProjectsByTeamAsync("NeuralNova"), serializerOptions);

            await ExportQueryToJsonAsync("q02", "date_2025-10-12.json",
                () => GetProjectsByDateAsync(new DateOnly(2025, 10, 12)), serializerOptions);

            await ExportQueryToJsonAsync("q03", "ai-ml.json",
                () => GetProjectsByCategoryAsync("AI-ML"), serializerOptions);

            await ExportQueryToJsonAsync("q04", "score_gt_90.json",
                () => GetHighScoringProjectsAsync(90m), serializerOptions);

            await ExportQueryToJsonAsync("q05", "top5_scores.json",
                () => GetTop5HighestScoringProjectsAsync(), serializerOptions);

            // ==========
            await ExportQueryToJsonAsync("q06", "2024_projects.json",
                () => GetProjectsInYear2024Async(), serializerOptions);

            await ExportQueryToJsonAsync("q07", "healthtech_gt_85.json",
                () => GetHealthTechHighScorersAsync(), serializerOptions);

            await ExportQueryToJsonAsync("q08", "sorted_by_date_score.json",
                () => GetProjectsSortedAsync(), serializerOptions);

            await ExportQueryToJsonAsync("q09", "count_per_category.json",
                () => GetProjectCountPerCategoryAsync(), serializerOptions);

            await ExportQueryToJsonAsync("q10", "byteforge_top3.json",
                () => GetTop3ByteForgeProjectsAsync(), serializerOptions);

            // ==========
            await ExportQueryToJsonAsync("q11", "category_averages.json",
                () => GetCategoryAveragesAsync(), serializerOptions);

            await ExportQueryToJsonAsync("q12", "smartcity_energy_above_avg.json",
                () => GetProjectsAboveCategoryAverageAsync(), serializerOptions);

            await ExportQueryToJsonAsync("q13", "ai_projects_high_score.json",
                () => GetAIProjectsWithHighScoreAsync(), serializerOptions);

            await ExportQueryToJsonAsync("q14", "top5_per_category.json",
                () => GetTop5PerCategoryAsync(), serializerOptions);

            await ExportQueryToJsonAsync("q15", "members5_above_global_avg.json",
                () => GetProjectsAboveGlobalAverageAsync(), serializerOptions);

            Console.WriteLine($"Queries exported to {_outputDirectory}");
        }

        private async Task ExportQueryToJsonAsync<T>(
            string queryNumber,
            string filename,
            Func<Task<List<T>>> queryFunc,
            JsonSerializerOptions options)
        {
            try
            {
                List<T> result = await queryFunc();
                string? json = JsonSerializer.Serialize(result, options);
                string? fullPath = Path.Combine(_outputDirectory, $"{queryNumber}_{filename}");
                await File.WriteAllTextAsync(fullPath, json);
                Console.WriteLine($"Exported {queryNumber}_{filename} ({result.Count} records)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to export {queryNumber}_{filename}: {ex.Message}");
            }
        }
    }

    
    // query results classes
    public class CategoryCountResult
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class CategoryAverageResult
    {
        public string Category { get; set; } = string.Empty;
        public decimal AverageScore { get; set; }
    }
}