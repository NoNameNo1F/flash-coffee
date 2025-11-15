using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FlashCoffee.Application.Repositories;
using FlashCoffee.Domain.SeedWork;

namespace FlashCoffee.Infrastructure;

public static class FlashCoffeeServiceCollectionExtensions
{
    public static IServiceCollection AddFlashCoffeeInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FlashCoffeeDbContext>(options =>
        {
            var flashCoffeeOptions = new FlashCoffeeOptions();
            configuration.GetSection("FlashCoffee").Bind(flashCoffeeOptions);
            var connectionString = flashCoffeeOptions.ConnectionStrings.Question;

            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IQuestionRepository, QuestionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}