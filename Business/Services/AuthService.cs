using Lug_crown.Business.Abstractions;
using Lug_crown.Contracts;
using Lug_crown.Models;
using Microsoft.Extensions.Configuration;

namespace Lug_crown.Services;

public sealed class AuthService(
	IUserRepository users,
	IGoogleIdentityValidator googleIdentityValidator,
	IJwtTokenService tokens,
	IConfiguration configuration) : IAuthService
{
	public async Task<AuthResult> LoginWithGoogleAsync(string idToken, CancellationToken cancellationToken)
	{
		var clientId = configuration["Authentication:Google:ClientId"];
		if (string.IsNullOrWhiteSpace(clientId))
			return AuthResult.Failed(AuthFailure.GoogleSignInNotConfigured);

		var identity = await googleIdentityValidator.ValidateAsync(idToken, clientId);
		if (identity is null)
			return AuthResult.Failed(AuthFailure.InvalidGoogleToken);

		if (!identity.EmailVerified || string.IsNullOrWhiteSpace(identity.Email))
			return AuthResult.Failed(AuthFailure.GoogleEmailNotVerified);

		var user = await users.FindByGoogleSubjectAsync(identity.Subject, cancellationToken);
		if (user is null)
		{
			user = await users.FindByEmailAsync(identity.Email, cancellationToken);
			if (user?.GoogleSubject is not null && user.GoogleSubject != identity.Subject)
				return AuthResult.Failed(AuthFailure.EmailLinkedToAnotherGoogleAccount);
		}

		if (user is null)
		{
			user = new ApplicationUser
			{
				Email = identity.Email,
				FullName = identity.Name ?? identity.Email,
				GoogleSubject = identity.Subject,
				Role = "Customer"
			};
			users.Add(user);
		}
		else
		{
			user.GoogleSubject ??= identity.Subject;
		}

		var (accessToken, expiresAt) = tokens.CreateAccessToken(user);
		user.RefreshTokens.Add(tokens.CreateRefreshToken(user.Id, out var rawRefreshToken));
		await users.SaveChangesAsync(cancellationToken);

		return AuthResult.Success(new AuthResponse(accessToken, rawRefreshToken, expiresAt, user.Email, user.Role));
	}

	public async Task<AuthResult> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
	{
		var hash = tokens.HashToken(refreshToken);
		var user = await users.FindByRefreshTokenHashAsync(hash, cancellationToken);
		var existingToken = user?.RefreshTokens.FirstOrDefault(token => token.TokenHash == hash);
		if (user is null || existingToken is null || !existingToken.IsActive)
			return AuthResult.Failed(AuthFailure.InvalidOrExpiredRefreshToken);

		existingToken.RevokedAtUtc = DateTime.UtcNow;

		var (accessToken, expiresAt) = tokens.CreateAccessToken(user);
		user.RefreshTokens.Add(tokens.CreateRefreshToken(user.Id, out var rawRefreshToken));
		await users.SaveChangesAsync(cancellationToken);

		return AuthResult.Success(new AuthResponse(accessToken, rawRefreshToken, expiresAt, user.Email, user.Role));
	}
}
