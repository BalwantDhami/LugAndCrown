namespace Lug_crown.Contracts;

public sealed record GoogleLoginRequest(string IdToken);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record AuthResponse(
	string AccessToken,
	string RefreshToken,
	DateTime ExpiresAtUtc,
	string Email,
	string Role);

