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
            // config
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // DbContext
            var optionsBuilder = new DbContextOptionsBuilder<HackathonDbContext>()
                .UseSqlServer(configuration.GetConnectionString("HackathonDB"));

            using HackathonDbContext dbContext = new HackathonDbContext(optionsBuilder.Options);
            await dbContext.Database.MigrateAsync();


            Menu menu = new Menu(dbContext, configuration);
            await menu.RunAsync();
        }
    }
}