using Lug_crown.Contracts;

namespace Lug_crown.Business.Abstractions;

public enum AuthFailure
{
	GoogleSignInNotConfigured,
	InvalidGoogleToken,
	GoogleEmailNotVerified,
	EmailLinkedToAnotherGoogleAccount,
	InvalidOrExpiredRefreshToken
}

public sealed record AuthResult(AuthResponse? Response, AuthFailure? Failure)
{
	public static AuthResult Success(AuthResponse response) => new(response, null);

	public static AuthResult Failed(AuthFailure failure) => new(null, failure);
}

public interface IAuthService
{
	Task<AuthResult> LoginWithGoogleAsync(string idToken, CancellationToken cancellationToken);

	Task<AuthResult> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
}
