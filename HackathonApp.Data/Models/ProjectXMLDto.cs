using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HackathonApp.Data.Models
{
    public class ProjectXmlDto
    {
        public int Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public decimal Score { get; set; }
        public int Members { get; set; }
        public string Captain { get; set; } = string.Empty;
    }
}