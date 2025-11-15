using FlashCoffee.Domain.QuestionAggregator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FlashCoffee.Infrastructure.Persistence;

public class FlashCoffeeDbContext : DbContext
{
    public DbSet<Question> Questions { get; set; }
    public DbSet<QuestionCategory> Categories { get; set; }
    public DbSet<QuestionTag> Tags { get; set; }

    public FlashCoffeeDbContext(DbContextOptions<FlashCoffeeDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // No need to configure here since we are using DI to provide options
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public class FlashCoffeeDbContextFactory : IDesignTimeDbContextFactory<FlashCoffeeDbContext>
    {
        public FlashCoffeeDbContext CreateDbContext(string[] args)
        {
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../FlashCoffee.ApiService");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var options = new FlashCoffeeOptions();
            configuration.GetSection("FlashCoffee").Bind(options);
            var connectionString = options.ConnectionStrings.Question;

            var optionsBuilder = new DbContextOptionsBuilder<FlashCoffeeDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new FlashCoffeeDbContext(optionsBuilder.Options);
        }
    }
}
