namespace Lug_crown.Business.Abstractions;

public sealed record GoogleIdentity(string Subject, string Email, string? Name, bool EmailVerified);

public interface IGoogleIdentityValidator
{
	Task<GoogleIdentity?> ValidateAsync(string idToken, string audience);
}
