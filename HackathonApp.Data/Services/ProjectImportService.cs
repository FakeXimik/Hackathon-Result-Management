using HackathonApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HackathonApp.Data.Services
{
    public class ProjectImportService
    {
        private readonly HackathonDbContext _context;

        public delegate void DataImportedHandler(int inserted, int updated, int skipped, TimeSpan duration);
        public event DataImportedHandler? DataImported;

        public ProjectImportService(HackathonDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

            // File import
        public async Task<ImportResult> ImportFromXmlAsync(string filePath)
        {
            ImportResult? result = new ImportResult();
            Stopwatch timer = Stopwatch.StartNew();

            try
            {
                
                XDocument? doc = await Task.Run(() => XDocument.Load(filePath));
                IEnumerable<XElement> projectElements = doc.Descendants("Project");

                
                foreach (XElement element in projectElements)
                {
                    try
                    {
                        // DTO validation
                        ProjectXmlDto? dto = ParseDto(element);

                        if (!ValidateDto(dto, result))
                        {
                            result.Skipped++;
                            continue;
                        }

                        // Update if duplicate, else insert new
                        if (await _context.Projects.AnyAsync(p => p.Id == dto.Id))
                        {
                            
                            await UpdateProjectAsync(dto);
                            result.Updated++;
                        }
                        else
                        {
                            
                            await InsertProjectAsync(dto);
                            result.Inserted++;
                        }
                    }
                    catch (FormatException ex)
                    {
                        string idValue = element.Element("Id")?.Value ?? "unknown";
                        result.Errors.Add($"Record Id='{idValue}': {ex.Message}");
                        result.Skipped++;
                    }
                    catch (Exception ex)
                    {
                        string idValue = element.Element("Id")?.Value ?? "unknown";
                        result.Errors.Add($"Record Id='{idValue}': Unexpected error - {ex.Message}");
                        result.Skipped++;
                    }
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Fatal import error: {ex.Message}");
            }

            timer.Stop();
            DataImported?.Invoke(result.Inserted, result.Updated, result.Skipped, timer.Elapsed);
            return result;
        }

        //Parse element into DTO
        private ProjectXmlDto ParseDto(XElement element)
        {
            
            int GetIntElement(string name)
            {
                XElement? elem = element.Element(name);
                if (elem == null || !int.TryParse(elem.Value, out int value))
                    throw new FormatException($"'{name}' element is missing or invalid");
                return value;
            }

            
            string GetStringElement(string name, int maxLength)
            {
                XElement? elem = element.Element(name);
                String? value = elem?.Value?.Trim() ?? string.Empty;
                if (value.Length > maxLength)
                    throw new FormatException($"'{name}' exceeds maximum length of {maxLength}");
                return value;
            }

            decimal GetDecimalElement(string name, decimal min, decimal max)
            {
                XElement? elem = element.Element(name);
                if (elem == null || !decimal.TryParse(elem.Value, out decimal value))
                    throw new FormatException($"'{name}' element is missing or invalid");
                if (value < min || value > max)
                    throw new FormatException($"'{name}' must be between {min} and {max}");
                return value;
            }

            DateTime GetDateElement(string name)
            {
                XElement? elem = element.Element(name);
                if (elem == null || !DateTime.TryParse(elem.Value, out DateTime value))
                    throw new FormatException($"'{name}' element is missing or has invalid date format");
                return value;
            }

            return new ProjectXmlDto
            {
                Id = GetIntElement("Id"), 
                TeamName = GetStringElement("TeamName", 100),
                ProjectName = GetStringElement("ProjectName", 120),
                Category = GetStringElement("Category", 50),
                EventDate = GetDateElement("EventDate"),
                Score = GetDecimalElement("Score", 0m, 100m),
                Members = GetIntElement("Members"), 
                Captain = GetStringElement("Captain", 100)
            };
        }

        // Check rules
        private bool ValidateDto(ProjectXmlDto dto, ImportResult result)
        {
            if (_context.Projects.Local.Any(p => p.Id == dto.Id))
            {
                result.Errors.Add($"Record {dto.Id}: Duplicate Id found in XML");
                return false;
            }

            if (dto.EventDate.Date > DateTime.Today)
            {
                result.Errors.Add($"Record {dto.Id}: EventDate ({dto.EventDate:yyyy-MM-dd}) cannot be in the future");
                return false;
            }

            return true;
        }

        // Put data into db
        private async Task InsertProjectAsync(ProjectXmlDto dto)
        {
            Project? entity = new Project
            {
                Id = dto.Id,
                TeamName = dto.TeamName,
                ProjectName = dto.ProjectName,
                Category = dto.Category,
                EventDate = DateOnly.FromDateTime(dto.EventDate), 
                Score = dto.Score,
                Members = dto.Members,
                Captain = dto.Captain
            };

            await _context.Projects.AddAsync(entity);
        }

        private async Task UpdateProjectAsync(ProjectXmlDto dto)
        {
            Project? entity = await _context.Projects.FindAsync(dto.Id);
            if (entity != null)
            {
                entity.TeamName = dto.TeamName;
                entity.ProjectName = dto.ProjectName;
                entity.Category = dto.Category;
                entity.EventDate = DateOnly.FromDateTime(dto.EventDate);
                entity.Score = dto.Score;
                entity.Members = dto.Members;
                entity.Captain = dto.Captain;
                _context.Projects.Update(entity);
            }
        }
    }
}