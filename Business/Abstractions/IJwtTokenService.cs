using Lug_crown.Models;

namespace Lug_crown.Business.Abstractions;

public interface IJwtTokenService
{
	(string Token, DateTime ExpiresAtUtc) CreateAccessToken(ApplicationUser user);

	RefreshToken CreateRefreshToken(Guid userId, out string rawToken);

	string HashToken(string rawToken);
}
