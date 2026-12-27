using Lug_crown.Business.Abstractions;
using Lug_crown.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Lug_crown.Business;

public static class DependencyInjection
{
	public static IServiceCollection AddBusiness(this IServiceCollection services)
	{
		services.AddScoped<IAuthService, AuthService>();
		services.AddSingleton<IJwtTokenService, JwtTokenService>();
		return services;
	}
}
