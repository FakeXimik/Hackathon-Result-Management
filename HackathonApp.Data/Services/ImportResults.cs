using System;
using System.Collections.Generic;
using System.Text;

namespace HackathonApp.Data.Services
{
    public class ImportResult
    {
        public int Inserted { get; set; }
        public int Updated { get; set; }
        public int Skipped { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}