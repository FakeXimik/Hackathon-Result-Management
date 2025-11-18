using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace HackathonApp.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<HackathonDbContext>
    {
        public HackathonDbContext CreateDbContext(string[] args)
        {
            // Hard-coded path to the base project. TO BE CHANGED 
            var config = new ConfigurationBuilder()
                .SetBasePath(@"C:\Users\Asus\source\repos\Hackathon-Result-Management\HackathonApp.Console")
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            return new HackathonDbContext(
                new DbContextOptionsBuilder<HackathonDbContext>()
                    .UseSqlServer(config.GetConnectionString("HackathonDB"))
                    .Options);
        }
    }
}