using Lug_crown.Business.Abstractions;
using Lug_crown.DataAccess.Authentication;
using Lug_crown.DataAccess.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lug_crown.DataAccess;

public static class DependencyInjection
{
	public static IServiceCollection AddDataAccess(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("DefaultConnection")
			?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

		services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddSingleton<IGoogleIdentityValidator, GoogleIdentityValidator>();
		return services;
	}

	public static async Task InitializeDataAccessAsync(this IServiceProvider services)
	{
		await using var scope = services.CreateAsyncScope();
		var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
		await db.Database.EnsureCreatedAsync();
	}
}
