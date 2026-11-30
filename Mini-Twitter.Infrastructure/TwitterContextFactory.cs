using Microsoft.EntityFrameworkCore.Design;

namespace Mini_Twitter.Infrastructure
{
    internal class TwitterContextFactory : IDesignTimeDbContextFactory<TwitterContext>
    {
        public TwitterContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");


            var optionsBuilder = new DbContextOptionsBuilder<TwitterContext>();

            optionsBuilder.UseSqlServer(connectionString);

            return new TwitterContext(optionsBuilder.Options);
        }
    }
}
