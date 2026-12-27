using Lug_crown.Business.Abstractions;
using Lug_crown.Contracts;
using Lug_crown.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Lug_crown.Services;

public sealed class AuthService(
	IUserRepository users,
	IGoogleIdentityValidator googleIdentityValidator,
	IJwtTokenService tokens,
	IConfiguration configuration,
	ILogger<AuthService> logger) : IAuthService
{
	public async Task<AuthResult> LoginWithGoogleAsync(string idToken, CancellationToken cancellationToken)
	{
		var clientId = configuration["Authentication:Google:ClientId"];
		if (string.IsNullOrWhiteSpace(clientId))
		{
			logger.LogError("Google sign-in is unavailable because its client ID is not configured.");
			return AuthResult.Failed(AuthFailure.GoogleSignInNotConfigured);
		}

		var identity = await googleIdentityValidator.ValidateAsync(idToken, clientId);
		if (identity is null)
		{
			logger.LogWarning("Google sign-in rejected an invalid identity token.");
			return AuthResult.Failed(AuthFailure.InvalidGoogleToken);
		}

		if (!identity.EmailVerified || string.IsNullOrWhiteSpace(identity.Email))
		{
			logger.LogWarning("Google sign-in rejected an identity with a missing or unverified email.");
			return AuthResult.Failed(AuthFailure.GoogleEmailNotVerified);
		}

		var user = await users.FindByGoogleSubjectAsync(identity.Subject, cancellationToken);
		if (user is null)
		{
			user = await users.FindByEmailAsync(identity.Email, cancellationToken);
			if (user?.GoogleSubject is not null && user.GoogleSubject != identity.Subject)
			{
				logger.LogWarning("Google sign-in was rejected because the email belongs to another Google account.");
				return AuthResult.Failed(AuthFailure.EmailLinkedToAnotherGoogleAccount);
			}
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

		logger.LogInformation("Google sign-in completed successfully.");
		return AuthResult.Success(new AuthResponse(accessToken, rawRefreshToken, expiresAt, user.Email, user.Role));
	}

	public async Task<AuthResult> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
	{
		var hash = tokens.HashToken(refreshToken);
		var user = await users.FindByRefreshTokenHashAsync(hash, cancellationToken);
		var existingToken = user?.RefreshTokens.FirstOrDefault(token => token.TokenHash == hash);
		if (user is null || existingToken is null || !existingToken.IsActive)
		{
			logger.LogWarning("A refresh attempt was rejected because the token is invalid, expired, or revoked.");
			return AuthResult.Failed(AuthFailure.InvalidOrExpiredRefreshToken);
		}

		existingToken.RevokedAtUtc = DateTime.UtcNow;

		var (accessToken, expiresAt) = tokens.CreateAccessToken(user);
		user.RefreshTokens.Add(tokens.CreateRefreshToken(user.Id, out var rawRefreshToken));
		await users.SaveChangesAsync(cancellationToken);

		logger.LogInformation("Refresh token rotation completed successfully.");
		return AuthResult.Success(new AuthResponse(accessToken, rawRefreshToken, expiresAt, user.Email, user.Role));
	}
}
