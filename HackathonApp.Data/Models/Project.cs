using System;
using System.Collections.Generic;
using System.Text;

namespace HackathonApp.Data.Models
{
    // Create a Project model (template with properties)
    public class Project
    {
        public int Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }
        public decimal Score { get; set; }
        public int Members { get; set; }
        public string Captain { get; set; } = string.Empty;
    }
}
